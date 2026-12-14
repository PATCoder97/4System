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

        public List<SparePartArea> GetAreas(string departmentCode)
        {
            CurrentAuthorization.Demand(ViewPermission);
            using (var context = new SparePartDbContext())
            {
                int departmentId = GetDepartmentId(context, departmentCode);
                return context.Areas.AsNoTracking().Where(area => area.DepartmentId == departmentId)
                    .OrderBy(area => area.Name).ToList();
            }
        }

        public DepartmentAreas GetDepartmentAreas(string departmentCode)
        {
            CurrentAuthorization.Demand(ViewPermission);
            using (var context = new SparePartDbContext())
            using (context.Database.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                DemandDepartment(context, departmentCode);
                var areas = from area in context.Areas.AsNoTracking()
                            join department in context.Departments on (int?)area.DepartmentId equals department.IdChild
                            where department.Id.StartsWith(departmentCode) && area.IsActive
                            select new { Area = area, DepartmentCode = department.Id };
                return new DepartmentAreas
                {
                    Options = areas.OrderBy(item => item.DepartmentCode).ThenBy(item => item.Area.Name)
                        .Select(item => new DepartmentAreaOption
                        {
                            Id = item.Area.Id,
                            Name = item.Area.Name,
                            DepartmentCode = item.DepartmentCode
                        }).ToList(),
                    Stock = (from stock in context.AreaStocks.AsNoTracking()
                             join item in areas on stock.AreaId equals item.Area.Id
                             where stock.Quantity > 0
                             select new MaterialAreaStock
                             {
                                 AreaId = stock.AreaId,
                                 AreaName = item.Area.Name,
                                 MaterialId = stock.MaterialId,
                                 StorageId = stock.StorageId,
                                 Quantity = stock.Quantity
                             }).ToList()
                };
            }
        }

        public List<AreaPosition> GetPositions(SparePartMaterial material, int storageId)
        {
            CurrentAuthorization.Demand(ViewPermission);
            using (var context = new SparePartDbContext())
            {
                int departmentId = GetDepartmentId(context, material.IdDept);
                var positions = (from area in context.Areas.AsNoTracking()
                                 where area.DepartmentId == departmentId
                                 join stock in context.AreaStocks.Where(stock => stock.MaterialId == material.Id && stock.StorageId == storageId)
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

        public void SaveArea(string departmentCode, int? areaId, string name)
        {
            CurrentAuthorization.Demand(AdminPermission);
            name = name?.Trim();
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
                throw new InvalidOperationException("請輸入區域名稱，上限為 100 個字元。");

            using (var context = new SparePartDbContext())
            using (var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                int departmentId = GetDepartmentId(context, departmentCode);
                string normalizedName = name.ToLowerInvariant();
                var sameName = context.Areas.SingleOrDefault(item => item.DepartmentId == departmentId
                    && item.Name.ToLower() == normalizedName);
                SparePartArea area;
                if (areaId.HasValue)
                {
                    area = context.Areas.SingleOrDefault(item => item.Id == areaId.Value
                        && item.DepartmentId == departmentId);
                    if (area == null || !area.IsActive)
                        throw new InvalidOperationException("找不到區域。");
                    if (sameName != null && sameName.Id != area.Id)
                        throw new InvalidOperationException("此部門已存在同名區域。");
                }
                else
                {
                    if (sameName?.IsActive == true)
                        throw new InvalidOperationException("此部門已存在同名區域。");
                    area = sameName ?? context.Areas.Add(new SparePartArea { DepartmentId = departmentId });
                }

                area.Name = name;
                area.IsActive = true;
                context.SaveChanges();
                transaction.Commit();
            }
        }

        public void DeleteArea(string departmentCode, int areaId)
        {
            CurrentAuthorization.Demand(AdminPermission);
            using (var context = new SparePartDbContext())
            using (var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                int departmentId = GetDepartmentId(context, departmentCode);
                var area = context.Areas.SingleOrDefault(item => item.Id == areaId && item.DepartmentId == departmentId && item.IsActive);
                if (area == null)
                    throw new InvalidOperationException("找不到區域。");
                var balances = context.AreaStocks.Where(stock => stock.AreaId == area.Id).ToList();
                if (balances.Any(stock => stock.Quantity > 0))
                    throw new InvalidOperationException("請先移出課庫與機邊庫的區域庫存，再刪除區域。");

                if (context.Transactions.Any(item => item.AreaId == area.Id))
                {
                    area.IsActive = false;
                }
                else
                {
                    context.AreaStocks.RemoveRange(balances);
                    context.SaveChanges();
                    context.Areas.Remove(area);
                }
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

    public sealed class DepartmentAreas
    {
        public List<DepartmentAreaOption> Options { get; set; } = new List<DepartmentAreaOption>();
        public List<MaterialAreaStock> Stock { get; set; } = new List<MaterialAreaStock>();
    }

    public sealed class DepartmentAreaOption
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DepartmentCode { get; set; }
    }

    public sealed class MaterialAreaStock
    {
        public int AreaId { get; set; }
        public string AreaName { get; set; }
        public int MaterialId { get; set; }
        public int StorageId { get; set; }
        public double Quantity { get; set; }
    }
}
