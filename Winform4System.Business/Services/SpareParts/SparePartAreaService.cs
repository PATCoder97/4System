using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using Winform4System.Core.Security;
using Winform4System.DataAccess;
using Winform4System.DataAccess.Entities.SpareParts;

namespace Winform4System.Business.Services.SpareParts
{
    public sealed class SparePartAreaService
    {
        private const string ViewPermission = "ASSET.SPARE_PART.VIEW";
        private const string AdminPermission = "ASSET.SPARE_PART.ADMIN";

        public List<SparePartArea> GetAreas(string departmentCode, int storageId)
        {
            CurrentAuthorization.Demand(ViewPermission);
            using (var context = new SparePartDbContext())
            {
                int departmentId = GetDepartmentId(context, departmentCode);
                return context.Areas.AsNoTracking().Where(area => area.DepartmentId == departmentId && area.StorageId == storageId)
                    .OrderBy(area => area.Name).ToList();
            }
        }

        public List<AreaInventoryRow> GetInventory(string departmentCode, int storageId)
        {
            CurrentAuthorization.Demand(ViewPermission);
            using (var context = new SparePartDbContext())
            using (context.Database.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                int departmentId = GetDepartmentId(context, departmentCode);
                var materials = (from material in context.Materials.AsNoTracking()
                                 join unit in context.Units on material.IdUnit equals unit.Id
                                 where material.IdDept == departmentCode && material.DelTime == null
                                 select new { Material = material, Unit = unit.DisplayName }).ToList();
                var balances = (from stock in context.AreaStocks.AsNoTracking()
                                join area in context.Areas on stock.AreaId equals area.Id
                                where area.DepartmentId == departmentId && area.StorageId == storageId
                                select new { Stock = stock, area.Name }).ToList().ToLookup(item => item.Stock.MaterialId);
                var rows = new List<AreaInventoryRow>();
                foreach (var item in materials.OrderBy(item => item.Material.Code))
                {
                    var material = item.Material;
                    var allocations = balances[material.Id];
                    foreach (var allocation in allocations.Where(allocation => allocation.Stock.Quantity > 0))
                        rows.Add(new AreaInventoryRow(material, item.Unit, allocation.Stock.AreaId, allocation.Name, allocation.Stock.Quantity));
                    double total = storageId == 1 ? material.QuantityInMachine : material.QuantityInStorage;
                    double remainder = total - allocations.Sum(allocation => allocation.Stock.Quantity);
                    if (remainder > 0 || !allocations.Any(allocation => allocation.Stock.Quantity > 0))
                        rows.Add(new AreaInventoryRow(material, item.Unit, null, "未分區", Math.Max(0, remainder)));
                }
                return rows;
            }
        }

        public List<AreaPosition> GetPositions(SparePartMaterial material, int storageId)
        {
            CurrentAuthorization.Demand(ViewPermission);
            using (var context = new SparePartDbContext())
            {
                int departmentId = GetDepartmentId(context, material.IdDept);
                var positions = (from area in context.Areas.AsNoTracking()
                                 where area.DepartmentId == departmentId && area.StorageId == storageId
                                 join stock in context.AreaStocks.Where(stock => stock.MaterialId == material.Id)
                                     on area.Id equals stock.AreaId into balances
                                 from balance in balances.DefaultIfEmpty()
                                 select new AreaPosition
                                 {
                                     Id = area.Id,
                                     Name = area.Name,
                                     IsActive = area.IsActive,
                                     Quantity = balance == null ? 0 : balance.Quantity
                                 }).OrderBy(position => position.Name).ToList();
                double total = storageId == 1 ? material.QuantityInMachine : material.QuantityInStorage;
                var unassigned = new AreaPosition { Id = 0, Name = "未分區", IsActive = true,
                    Quantity = Math.Max(0, total - positions.Sum(position => position.Quantity)) };
                positions.RemoveAll(position => !position.IsActive);
                positions.Insert(0, unassigned);
                return positions;
            }
        }

        public void SaveArea(string departmentCode, int storageId, int? areaId, string name, bool isActive)
        {
            CurrentAuthorization.Demand(AdminPermission);
            name = name?.Trim();
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
                throw new InvalidOperationException("請輸入區域名稱，上限為 100 個字元。");

            using (var context = new SparePartDbContext())
            using (var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                int departmentId = GetDepartmentId(context, departmentCode);
                if ((storageId != 1 && storageId != 2) || !context.Storages.Any(storage => storage.Id == storageId))
                    throw new InvalidOperationException("備品倉庫無效。");

                SparePartArea area;
                if (areaId.HasValue)
                {
                    area = context.Areas.SingleOrDefault(item => item.Id == areaId.Value
                        && item.DepartmentId == departmentId && item.StorageId == storageId);
                    if (area == null)
                        throw new InvalidOperationException("找不到區域。");
                    if (!isActive && context.AreaStocks.Any(stock => stock.AreaId == area.Id && stock.Quantity > 0))
                        throw new InvalidOperationException("請先移出區域庫存，再停用區域。");
                }
                else
                {
                    area = new SparePartArea { DepartmentId = departmentId, StorageId = storageId };
                    context.Areas.Add(area);
                }

                string normalizedName = name.ToLowerInvariant();
                if (context.Areas.Any(item => item.DepartmentId == departmentId && item.StorageId == storageId
                    && item.Id != area.Id && item.Name.ToLower() == normalizedName))
                    throw new InvalidOperationException("此倉庫已存在同名區域。");

                area.Name = name;
                area.IsActive = isActive;
                context.SaveChanges();
                transaction.Commit();
            }
        }

        internal static void DemandDepartment(SparePartDbContext context, string departmentCode)
        {
            if (!string.IsNullOrWhiteSpace(departmentCode)
                && (CurrentAuthorization.HasPermission(AdminPermission) || CurrentAuthorization.HasPermission("ASSET.SPARE_PART.APPROVE")))
                return;

            string userId = CurrentAuthorization.UserId;
            string userDepartment = context.Users.Where(user => user.Id == userId)
                .Select(user => user.IdDepartment).FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(departmentCode) && !string.IsNullOrWhiteSpace(userDepartment))
            {
                string prefix = userDepartment.Substring(0, Math.Min(2, userDepartment.Length));
                if (departmentCode.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return;
            }
            throw new UnauthorizedAccessException("您沒有此部門的區域庫存權限。");
        }

        private static int GetDepartmentId(SparePartDbContext context, string departmentCode)
        {
            DemandDepartment(context, departmentCode);
            int? departmentId = context.Departments.Where(department => department.Id == departmentCode && department.IsActive)
                .Select(department => department.IdChild).SingleOrDefault();
            if (!departmentId.HasValue)
                throw new InvalidOperationException("找不到啟用的部門。");
            return departmentId.Value;
        }
    }

    public sealed class AreaPosition
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public double Quantity { get; set; }
    }

    public sealed class AreaInventoryRow
    {
        public AreaInventoryRow(SparePartMaterial material, string unit, int? areaId, string areaName, double quantity)
        {
            MaterialId = material.Id;
            Code = material.Code;
            DisplayName = material.DisplayName;
            Unit = unit;
            Location = material.Location;
            AreaId = areaId;
            AreaName = areaName;
            Quantity = quantity;
            IsMaterialActive = material.IsDisable != true;
        }

        public int MaterialId { get; }
        public string Code { get; }
        public string DisplayName { get; }
        public string Unit { get; }
        public string Location { get; }
        public int? AreaId { get; }
        public string AreaName { get; }
        public double Quantity { get; }
        public bool IsMaterialActive { get; }
    }
}
