using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Reflection;
using Winform4System.DataAccess;
using Winform4System.DataAccess.Entities.SpareParts;

namespace Winform4System.Business.Services.SpareParts
{
    public class SparePartTransactionService
    {
        SparePartLogger logger;

        private static SparePartTransactionService instance;

        public static SparePartTransactionService Instance
        {
            get { if (instance == null) instance = new SparePartTransactionService(); return instance; }
            private set { instance = value; }
        }

        private SparePartTransactionService() { logger = new SparePartLogger(MethodBase.GetCurrentMethod().DeclaringType.FullName); }

        public List<SparePartTransaction> GetList()
        {
            try
            {
                using (var _context = new SparePartDbContext())
                {
                    return _context.Transactions.Include(item => item.Area).ToList();
                }
            }
            catch (Exception ex)
            {
                logger.Error(MethodBase.GetCurrentMethod().ReflectedType.Name, ex.ToString());
                throw;
            }
        }

        public List<SparePartTransaction> GetListByDate(DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                using (var _context = new SparePartDbContext())
                {
                    return _context.Transactions.Where(r => r.CreatedDate >= dateFrom && r.CreatedDate <= dateTo).ToList();
                }
            }
            catch (Exception ex)
            {
                logger.Error(MethodBase.GetCurrentMethod().ReflectedType.Name, ex.ToString());
                throw;
            }
        }

        public List<SparePartTransaction> GetUnnotifiedTransactions()
        {
            try
            {
                using (var _context = new SparePartDbContext())
                {
                    return _context.Transactions.Where(r => r.NotifyDate == null).ToList();
                }
            }
            catch (Exception ex)
            {
                logger.Error(MethodBase.GetCurrentMethod().ReflectedType.Name, ex.ToString());
                throw;
            }
        }

        public List<SparePartTransaction> GetListByidMaterial(int idMaterial)
        {
            try
            {
                using (var _context = new SparePartDbContext())
                {
                    return _context.Transactions.Include(item => item.Area).Where(r => r.MaterialId == idMaterial).ToList();
                }
            }
            catch (Exception ex)
            {
                logger.Error(MethodBase.GetCurrentMethod().ReflectedType.Name, ex.ToString());
                throw;
            }
        }

        public SparePartTransaction GetItemById(int id)
        {
            try
            {
                using (var _context = new SparePartDbContext())
                {
                    return _context.Transactions.FirstOrDefault(r => r.Id == id);
                }
            }
            catch (Exception ex)
            {
                logger.Error(MethodBase.GetCurrentMethod().ReflectedType.Name, ex.ToString());
                throw;
            }
        }

        public bool Add(SparePartTransaction item)
        {
            try
            {
                using (var _context = new SparePartDbContext())
                using (var transaction = _context.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    if ((item.AreaId.HasValue || item.TransferGroupId.HasValue) && IsTransfer(item))
                        return false;
                    AddToContext(_context, item);
                    int affectedRecords = _context.SaveChanges();
                    transaction.Commit();
                    return affectedRecords > 0;
                }
            }
            catch (Exception ex)
            {
                logger.Error(MethodBase.GetCurrentMethod().ReflectedType.Name, ex.ToString());
                return false;
            }
        }

        public bool AddRange(List<SparePartTransaction> items)
        {
            try
            {
                using (var _context = new SparePartDbContext())
                using (var transaction = _context.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    if (items == null || items.Count == 0)
                        return false;

                    foreach (var transfer in items.Where(IsTransfer).GroupBy(item => item.TransferGroupId)
                        .Where(group => group.Key.HasValue || group.Any(item => item.AreaId.HasValue)))
                    {
                        var pair = transfer.ToList();
                        if (!transfer.Key.HasValue || pair.Count != 2 || pair[0].MaterialId != pair[1].MaterialId
                            || pair[0].Quantity >= 0 || pair[1].Quantity != -pair[0].Quantity
                            || (pair[0].StorageId == pair[1].StorageId && pair[0].AreaId == pair[1].AreaId))
                            throw new InvalidOperationException("區域轉庫必須同時包含有效的移出與移入交易。");
                    }

                    foreach (var item in items)
                        AddToContext(_context, item);

                    int affectedRecords = _context.SaveChanges();
                    transaction.Commit();
                    return affectedRecords > 0;
                }
            }
            catch (Exception ex)
            {
                logger.Error(MethodBase.GetCurrentMethod().ReflectedType.Name, ex.ToString());
                return false;
            }
        }

        private static bool IsTransfer(SparePartTransaction item) =>
            string.Equals(item.TransactionType?.Trim(), "transfer", StringComparison.OrdinalIgnoreCase);

        internal static void AddToContext(SparePartDbContext context, SparePartTransaction item)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            string transactionType = (item.TransactionType ?? string.Empty).Trim().ToLowerInvariant();
            if (transactionType != "in"
                && transactionType != "out"
                && transactionType != "transfer"
                && transactionType != "check")
            {
                throw new InvalidOperationException("備品交易類型無效。");
            }

            if (item.StorageId != 1 && item.StorageId != 2)
                throw new InvalidOperationException("備品倉庫無效。");
            if (double.IsNaN(item.Quantity) || double.IsInfinity(item.Quantity))
                throw new InvalidOperationException("交易數量無效。");

            var material = context.Materials.FirstOrDefault(candidate => candidate.Id == item.MaterialId);
            if (material == null || material.DelTime.HasValue || material.IsDisable == true)
                throw new InvalidOperationException("找不到需要更新庫存的物料。");

            double warehouseQuantity = item.StorageId == 1
                ? material.QuantityInMachine
                : material.QuantityInStorage;
            var warehouseAreaIds = context.Areas.Where(area => area.StorageId == item.StorageId)
                .Select(area => area.Id).ToList();
            context.AreaStocks.Where(stock => stock.MaterialId == material.Id
                && warehouseAreaIds.Contains(stock.AreaId)).Load();
            var balances = context.AreaStocks.Local.Where(stock => stock.MaterialId == material.Id
                && warehouseAreaIds.Contains(stock.AreaId)).ToList();
            var areaStock = balances.SingleOrDefault(stock => stock.AreaId == item.AreaId);
            if (item.AreaId.HasValue || item.TransferGroupId.HasValue)
                SparePartAreaService.DemandDepartment(context, material.IdDept);
            if (item.AreaId.HasValue)
            {
                bool validArea = (from area in context.Areas
                                  join department in context.Departments on (int?)area.DepartmentId equals department.IdChild
                                  where area.Id == item.AreaId.Value && area.StorageId == item.StorageId
                                      && area.IsActive && department.Id == material.IdDept && department.IsActive
                                  select area.Id).Any();
                if (!validArea)
                    throw new InvalidOperationException("區域與物料部門或倉庫不符，或區域已停用。");
            }

            double previousQuantity = item.AreaId.HasValue ? areaStock?.Quantity ?? 0 : warehouseQuantity;
            double updatedQuantity;
            double savedQuantity;

            switch (transactionType)
            {
                case "in":
                    EnsurePositiveQuantity(item.Quantity);
                    updatedQuantity = previousQuantity + item.Quantity;
                    savedQuantity = item.Quantity;
                    break;

                case "out":
                    EnsurePositiveQuantity(item.Quantity);
                    updatedQuantity = previousQuantity - item.Quantity;
                    if (updatedQuantity < 0)
                        throw new InvalidOperationException("領用數量大於目前庫存數量。");
                    savedQuantity = -item.Quantity;
                    break;

                case "transfer":
                    if (item.Quantity == 0)
                        throw new InvalidOperationException("轉庫數量不得為零。");
                    updatedQuantity = previousQuantity + item.Quantity;
                    if (updatedQuantity < 0)
                        throw new InvalidOperationException("轉庫數量大於目前庫存數量。");
                    savedQuantity = item.Quantity;
                    break;

                default:
                    if (item.Quantity < 0)
                        throw new InvalidOperationException("盤點數量不得小於零。");
                    updatedQuantity = item.Quantity;
                    savedQuantity = updatedQuantity - previousQuantity;
                    break;
            }

            double warehouseAfter = item.AreaId.HasValue ? warehouseQuantity + savedQuantity : updatedQuantity;
            double allocated = balances.Sum(stock => stock.Quantity) + (item.AreaId.HasValue ? savedQuantity : 0);
            if (double.IsInfinity(warehouseAfter) || warehouseAfter < 0 || warehouseAfter + 0.000000001 < allocated)
                throw new InvalidOperationException("未分區庫存不足，請選擇有庫存的區域。");

            if (item.AreaId.HasValue)
            {
                if (areaStock == null)
                {
                    areaStock = new SparePartAreaStock { MaterialId = material.Id, AreaId = item.AreaId.Value };
                    context.AreaStocks.Add(areaStock);
                }
                areaStock.Quantity = updatedQuantity;
                item.AreaAfterQuantity = updatedQuantity;
            }

            if (item.StorageId == 1)
                material.QuantityInMachine = warehouseAfter;
            else
                material.QuantityInStorage = warehouseAfter;

            item.TransactionType = transactionType;
            item.Quantity = savedQuantity;
            item.AftQuantity = warehouseAfter;
            item.TotalQuantity = material.QuantityInMachine + material.QuantityInStorage;
            context.Transactions.Add(item);
        }

        private static void EnsurePositiveQuantity(double quantity)
        {
            if (quantity <= 0)
                throw new InvalidOperationException("交易數量需大於零。");
        }

        public bool AddOrUpdate(SparePartTransaction item)
        {
            try
            {
                using (var _context = new SparePartDbContext())
                {
                    if (item.AreaId.HasValue || item.TransferGroupId.HasValue || (item.Id != 0 && _context.Transactions
                        .Any(existing => existing.Id == item.Id && (existing.AreaId.HasValue || existing.TransferGroupId.HasValue))))
                        throw new InvalidOperationException("不可直接修改區域交易。");
                    _context.Transactions.AddOrUpdate(item);
                    int affectedRecords = _context.SaveChanges();
                    return affectedRecords > 0;
                }
            }
            catch (Exception ex)
            {
                logger.Error(MethodBase.GetCurrentMethod().ReflectedType.Name, ex.ToString());
                return false;
            }
        }

        public bool RemoveById(int id)
        {
            try
            {
                using (var _context = new SparePartDbContext())
                {
                    var itemRemove = _context.Transactions.FirstOrDefault(r => r.Id == id);
                    if (itemRemove?.AreaId != null || itemRemove?.TransferGroupId != null)
                        throw new InvalidOperationException("不可直接刪除區域交易。");
                    _context.Transactions.Remove(itemRemove);

                    int affectedRecords = _context.SaveChanges();
                    return affectedRecords > 0;
                }
            }
            catch (Exception ex)
            {
                logger.Error(MethodBase.GetCurrentMethod().ReflectedType.Name, ex.ToString());
                throw;
            }
        }
    }
}
