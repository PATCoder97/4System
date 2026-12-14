using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Winform4System.Business.Services.SpareParts;
using System.Windows.Media.Media3D;
using Winform4System.DataAccess.Entities.SpareParts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using Winform4System.Forms.SpareParts;

using Winform4System.Helpers;

namespace Winform4System.Forms.SpareParts
{
    public partial class SparePartTransactionForm : DevExpress.XtraEditors.XtraForm
    {
        private const int RecoveryOptionNoneValue = 0;
        private const int RecoveryOptionScrapValue = 1;
        private const int RecoveryOptionRestockValue = 2;

        public SparePartTransactionForm()
        {
            InitializeComponent();
            SparePartPermissionUi.Apply(this);
            InitializeIcon();
        }

        public string eventInfo = "";
        public int idMaterial = -1;
        public int? PreferredStorageId { get; set; }
        public int? PreferredAreaId { get; set; }

        SparePartTransaction transaction = new SparePartTransaction();
        SparePartMaterial material;
        List<SparePartStorage> storages;
        private List<WarehousePosition> positions;
        private WarehousePosition SourcePosition => positions?.FirstOrDefault(position => position.Key == cbbStorageFrom.EditValue as string);
        private WarehousePosition DestinationPosition => positions?.FirstOrDefault(position => position.Key == cbbStorageTo.EditValue as string);

        List<LayoutControlItem> lcControls;
        List<LayoutControlItem> lcImpControls;
        Dictionary<LayoutControlItem, string> lcBaseTexts = new Dictionary<LayoutControlItem, string>();

        private void InitializeIcon()
        {
            btnEdit.ImageOptions.SvgImage = SvgIconCatalog.Edit;
            btnDelete.ImageOptions.SvgImage = SvgIconCatalog.Delete;
            btnConfirm.ImageOptions.SvgImage = SvgIconCatalog.Confirm;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // BarManager chỉ hoàn tất chiều cao dock sau khi cửa sổ được hiển thị.
            AdjustFormSize();
        }

        private void AdjustFormSize()
        {
            if (lcControls == null || lcControls.Count == 0) return;
            // Đo trên chiều rộng hiện tại sau khi các dòng theo nghiệp vụ đã được ẩn/hiện.
            layoutControl1.PerformLayout();
            layoutControl1.Root.BestFit();
            layoutControl1.BestFit();
            var preferred = layoutControl1.GetPreferredSize(new Size(layoutControl1.ClientSize.Width, 0));
            int breathingRoom = Math.Max(8, (int)Math.Round(8 * DeviceDpi / 96f));
            int naturalHeight = barDockControlTop.Height + Math.Max(preferred.Height, Root.MinSize.Height) + breathingRoom;
            int availableHeight = Screen.FromControl(this).WorkingArea.Height - (Height - ClientSize.Height) - breathingRoom * 2;
            ClientSize = new Size(ClientSize.Width, Math.Min(naturalHeight, availableHeight));
            layoutControl1.AutoScroll = true;
        }

        private int GetSelectedRecoveryOptionValue()
        {
            return int.TryParse(cbbRecoveryOption.EditValue?.ToString(), out int optionValue)
                ? optionValue
                : RecoveryOptionNoneValue;
        }

        private string GetSelectedRecoveryOption()
        {
            switch (GetSelectedRecoveryOptionValue())
            {
                case RecoveryOptionScrapValue:
                    return SparePartRecoveryConstants.RecoveryOptionScrap;
                case RecoveryOptionRestockValue:
                    return SparePartRecoveryConstants.RecoveryOptionRestock;
                default:
                    return SparePartRecoveryConstants.RecoveryOptionNone;
            }
        }

        private void cbbRecoveryOption_EditValueChanged(object sender, EventArgs e)
        {
            UpdateRecoverySectionVisibility();
        }

        private void btnViewGuideDocs_Click(object sender, EventArgs e)
        {
            var guides = SparePartRecoveryService.Instance.GetGuideList();
            if (guides.Count == 0)
            {
                XtraMessageBox.Show("目前尚未上傳報廢指引。", SparePartConfiguration.SoftNameTW,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SparePartRecoveryFileHelper.OpenGuideFiles(guides);
        }

        private void LoadRecoveryLookups()
        {
            if (material == null)
            {
                return;
            }

            var activeUsers = SparePartUserService.Instance.GetList()
                .Where(r => (r.Status ?? 0) == 0
                    && !string.IsNullOrWhiteSpace(r.IdDepartment)
                    && r.IdDepartment.StartsWith(material.IdDept, StringComparison.OrdinalIgnoreCase))
                .OrderBy(r => r.Id)
                .ThenBy(r => r.DisplayName)
                .ToList();

            sleAssignedUser.Properties.DataSource = activeUsers;
            sleAssignedUser.EditValue = SparePartConfiguration.LoginUser.Id;

            cbbRestockStorage.Properties.DataSource = storages;
            cbbRestockStorage.EditValue = storages.FirstOrDefault(r => r.Id == 2)?.Id ?? storages.FirstOrDefault()?.Id;
        }

        private void UpdateRecoverySectionVisibility()
        {
            bool isIssue = eventInfo == "領用";
            int option = GetSelectedRecoveryOptionValue();
            bool showRecoveryFields = isIssue && option != RecoveryOptionNoneValue;
            bool isScrap = isIssue && option == RecoveryOptionScrapValue;
            bool isRestock = isIssue && option == RecoveryOptionRestockValue;

            lcRecoveryOption.Visibility = isIssue
                ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always
                : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            lcRecoveryNote.Visibility = showRecoveryFields
                ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always
                : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            lcAssignedUser.Visibility = isScrap
                ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always
                : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            lcPlannedDisposeDate.Visibility = isScrap
                ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always
                : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            lcGuideDocs.Visibility = isScrap
                ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always
                : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            lcRestockStorage.Visibility = isRestock
                ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always
                : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            RebuildRequiredItems();
            RefreshLayoutCaptions();
            AdjustFormSize();
        }

        private void RebuildRequiredItems()
        {
            lcImpControls = new List<LayoutControlItem> { lcStorageFrom, lcStorageTo, lcQuantity };

            switch (eventInfo)
            {
                case "領用":
                    lcImpControls.Add(lcDesc);
                    if (GetSelectedRecoveryOptionValue() == RecoveryOptionScrapValue)
                    {
                        lcImpControls.Add(lcAssignedUser);
                        lcImpControls.Add(lcPlannedDisposeDate);
                    }

                    if (GetSelectedRecoveryOptionValue() == RecoveryOptionRestockValue)
                    {
                        lcImpControls.Add(lcRestockStorage);
                    }
                    break;
                case "收貨":
                    lcImpControls.Add(lcPrice);
                    break;
                case "盤點":
                    lcImpControls.Add(lcDesc);
                    break;
            }
        }

        private void RefreshLayoutCaptions()
        {
            foreach (var item in lcControls)
            {
                if (!lcBaseTexts.ContainsKey(item))
                {
                    lcBaseTexts[item] = item.Text.Replace("<color=#000000>", string.Empty)
                        .Replace("</color>", string.Empty)
                        .Replace("<color=red>*</color>", string.Empty);
                }

                string baseText = lcBaseTexts[item];
                item.AllowHtmlStringInCaption = true;
                item.Text = $"<color=#000000>{baseText}</color>";

                bool isRequired = lcImpControls.Contains(item)
                    && item.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always
                    && (!item.TextVisible || item.Control == null || item.Control.Enabled);

                if (isRequired)
                {
                    item.Text += "<color=red>*</color>";
                }
            }
        }

        private bool EnsureMaterialActive(bool closeWhenBlocked = false)
        {
            if (material == null)
            {
                SparePartMessage.MsgError("找不到對應物料");
                if (closeWhenBlocked) Close();
                return false;
            }

            if (material.IsDisable == true)
            {
                XtraMessageBox.Show("停用中的物料不可進行庫存作業。", SparePartConfiguration.SoftNameTW,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (closeWhenBlocked) Close();
                return false;
            }

            return true;
        }

        private void LockControl()
        {
            Text = $"新增{eventInfo}事件";

            btnConfirm.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            btnEdit.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            btnDelete.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;

            txbStorageFromQuantity.Enabled = false;
            txbStorageToQuantity.Enabled = false;

            lcPrice.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            lcExpDate.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;


            switch (eventInfo)
            {
                case "收貨":
                    cbbStorageTo.Properties.DataSource = positions.Where(position => position.StorageId == 2).ToList();
                    cbbStorageTo.EditValue = GetInitialPosition(2);
                    cbbStorageTo.Enabled = true;
                    cbbStorageFrom.Enabled = false;

                    lcPrice.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    lcExpDate.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                    break;

                case "調撥":
                    cbbStorageTo.EditValue = GetInitialPosition(1);
                    cbbStorageTo.Enabled = true;
                    cbbStorageFrom.Enabled = false;
                    break;

                case "領用":
                    cbbStorageFrom.Enabled = true;
                    cbbStorageTo.Enabled = false;
                    if (PreferredAreaId.HasValue || PreferredStorageId.HasValue)
                        cbbStorageFrom.EditValue = GetInitialSourcePosition();

                    break;

                case "轉庫":

                    cbbStorageFrom.EditValue = GetInitialSourcePosition();
                    cbbStorageTo.Enabled = true;
                    cbbStorageFrom.Enabled = true;
                    break;

                case "盤點": goto case "領用";
                default:
                    break;
            }

            UpdateRecoverySectionVisibility();
        }

        private void SparePartTransactionForm_Load(object sender, EventArgs e)
        {
            lcControls = new List<LayoutControlItem>()
            {
                lcStorageFrom, lcStorageTo, lcStorageFromQuantity, lcStorageToQuantity,
                lcQuantity, lcDesc, lcPrice, lcExpDate,
                lcRecoveryOption, lcAssignedUser,
                lcPlannedDisposeDate, lcRestockStorage, lcRecoveryNote, lcGuideDocs
            };

            foreach (var item in lcControls.Where(r => r != null))
            {
                if (!lcBaseTexts.ContainsKey(item))
                {
                    lcBaseTexts[item] = item.Text;
                }
            }

            storages = SparePartStorageService.Instance.GetList();
            material = SparePartMaterialService.Instance.GetItemById(idMaterial);
            if (!EnsureMaterialActive(true))
            {
                return;
            }

            var areaService = new SparePartAreaService();
            positions = storages.Where(storage => storage.Id == 1 || storage.Id == 2)
                .SelectMany(storage => areaService.GetPositions(material, storage.Id)
                    .Select(area => new WarehousePosition(storage, area, material, eventInfo == "盤點"))).ToList();
            cbbStorageFrom.Properties.DisplayMember = cbbStorageTo.Properties.DisplayMember = "DisplayName";
            cbbStorageFrom.Properties.ValueMember = cbbStorageTo.Properties.ValueMember = "Key";
            cbbStorageFrom.Properties.DataSource = positions;
            cbbStorageTo.Properties.DataSource = positions;

            lcBaseTexts[lcQuantity] = lcBaseTexts[lcQuantity].Replace("事件", eventInfo);
            LoadRecoveryLookups();

            LockControl();
        }

        private void cbbStorageFrom_EditValueChanged(object sender, EventArgs e)
        {
            var source = SourcePosition;
            txbStorageFromQuantity.EditValue = source?.Quantity;
            if (eventInfo == "轉庫" && positions != null)
            {
                cbbStorageTo.Properties.DataSource = positions.Where(position => position.Key != source?.Key).ToList();
                if (DestinationPosition == null || DestinationPosition.Key == source?.Key)
                    cbbStorageTo.EditValue = null;
            }
        }

        private void cbbStorageTo_EditValueChanged(object sender, EventArgs e)
        {
            txbStorageToQuantity.EditValue = DestinationPosition?.Quantity;
        }

        private string GetInitialPosition(int defaultStorageId)
        {
            int storageId = eventInfo == "收貨" ? 2 : PreferredStorageId ?? defaultStorageId;
            return (positions.FirstOrDefault(position => position.StorageId == storageId && position.AreaId == PreferredAreaId)
                ?? positions.FirstOrDefault(position => position.StorageId == storageId && !position.AreaId.HasValue))?.Key;
        }

        private string GetInitialSourcePosition()
        {
            if (PreferredAreaId.HasValue && !PreferredStorageId.HasValue)
            {
                var stocked = positions.Where(position => position.AreaId == PreferredAreaId && position.Quantity > 0)
                    .OrderByDescending(position => position.StorageId).FirstOrDefault();
                if (stocked != null)
                    return stocked.Key;
            }
            return GetInitialPosition(2);
        }

        private void btnConfirm_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            material = SparePartMaterialService.Instance.GetItemById(idMaterial);
            if (!EnsureMaterialActive())
            {
                return;
            }

            // Kiểm tra xem đã điền đầy đủ thông tin yêu cầu hay chưa
            bool IsValidate = true;

            foreach (var item in lcImpControls)
            {
                if (item.Control is BaseEdit baseEdit)
                {
                    if (item.Enabled == false || item.Visibility != DevExpress.XtraLayout.Utils.LayoutVisibility.Always) continue;
                    if (string.IsNullOrEmpty(baseEdit.EditValue?.ToString()))
                    {
                        IsValidate = false;
                        break; // Dừng vòng lặp ngay khi phát hiện lỗi
                    }
                }
            }

            if (!IsValidate)
            {
                SparePartMessage.MsgError("請填寫所有信息<color=red>(*)</color>");
                return;
            }


            bool result = false;
            transaction.MaterialId = idMaterial;
            transaction.CreatedDate = DateTime.Now;
            transaction.Desc = txbDesc.EditValue?.ToString();
            transaction.UserDo = SparePartConfiguration.LoginUser.Id;

            double.TryParse(txbStorageFromQuantity.EditValue?.ToString(), out double storageQuantityFrom);
            if (!double.TryParse(txbQuantity.EditValue?.ToString(), out double quantity)
                || double.IsNaN(quantity) || double.IsInfinity(quantity) || quantity < 0 || (quantity == 0 && eventInfo != "盤點"))
            {
                SparePartMessage.MsgError("請輸入有效的交易數量。");
                return;
            }

            var source = SourcePosition;
            var destination = DestinationPosition;
            if (((eventInfo == "領用" || eventInfo == "轉庫" || eventInfo == "盤點") && source == null)
                || ((eventInfo == "收貨" || eventInfo == "調撥" || eventInfo == "轉庫") && destination == null)
                || (eventInfo == "轉庫" && source.Key == destination.Key))
            {
                SparePartMessage.MsgError("請選擇有效的倉庫與區域。");
                return;
            }

            switch (eventInfo)
            {
                case "收貨":

                    var newPrice = Convert.ToInt32(txbPrice.EditValue);
                    if (newPrice <= 0)
                    {
                        XtraMessageBox.Show($"單價不得小於零", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    transaction.TransactionType = "in";
                    transaction.Quantity = quantity;
                    transaction.StorageId = destination.StorageId;
                    transaction.AreaId = destination.AreaId;

                    result = SparePartTransactionService.Instance.Add(transaction);
                    if (!result)
                    {
                        SparePartMessage.MsgErrorDB();
                        return;
                    }

                    var resultUpdate = SparePartPriceService.Instance.Add(new SparePartPrice()
                    {
                        MaterialId = idMaterial,
                        Price = newPrice,
                        ChangedAt = DateTime.Now,
                        ChangedBy = SparePartConfiguration.LoginUser.Id
                    });

                    if (!string.IsNullOrEmpty(txbExpDate.Text))
                    {
                        material = SparePartMaterialService.Instance.GetItemById(idMaterial);

                        material.ExpDate = txbExpDate.DateTime;
                        SparePartMaterialService.Instance.AddOrUpdate(material);
                    }

                    break;

                case "調撥":

                    transaction.TransactionType = "in";
                    transaction.Quantity = quantity;
                    transaction.StorageId = destination.StorageId;
                    transaction.AreaId = destination.AreaId;

                    result = SparePartTransactionService.Instance.Add(transaction);

                    break;

                case "領用":

                    if (quantity > storageQuantityFrom)
                    {
                        XtraMessageBox.Show($"{eventInfo}數量大於庫存數量", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    result = SparePartRecoveryService.Instance.CreateIssueTransactionWithRecovery(
                        idMaterial,
                        source.StorageId,
                        quantity,
                        txbDesc.EditValue?.ToString(),
                        SparePartConfiguration.LoginUser.Id,
                        GetSelectedRecoveryOption(),
                        sleAssignedUser.EditValue?.ToString(),
                        dePlannedDisposeDate.EditValue == null
                            ? (DateTime?)null
                            : dePlannedDisposeDate.DateTime.Date,
                        cbbRestockStorage.EditValue == null
                            ? (int?)null
                            : Convert.ToInt32(cbbRestockStorage.EditValue),
                        memoRecoveryNote.EditValue?.ToString(),
                        out string recoveryMessage,
                        source.AreaId);

                    if (!result)
                    {
                        SparePartMessage.MsgError(string.IsNullOrWhiteSpace(recoveryMessage)
                            ? "建立領用與回收單失敗。"
                            : recoveryMessage);
                        return;
                    }

                    break;

                case "轉庫":

                    if (quantity > storageQuantityFrom)
                    {
                        XtraMessageBox.Show($"{eventInfo}數量大於庫存數量", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    Guid transferGroupId = Guid.NewGuid();
                    var transferTransactions = new List<SparePartTransaction>
                    {
                        new SparePartTransaction
                        {
                            MaterialId = idMaterial,
                            CreatedDate = transaction.CreatedDate,
                            Desc = transaction.Desc,
                            UserDo = transaction.UserDo,
                            TransactionType = "transfer",
                            Quantity = -quantity,
                            StorageId = source.StorageId,
                            AreaId = source.AreaId,
                            TransferGroupId = transferGroupId
                        },
                        new SparePartTransaction
                        {
                            MaterialId = idMaterial,
                            CreatedDate = transaction.CreatedDate,
                            Desc = transaction.Desc,
                            UserDo = transaction.UserDo,
                            TransactionType = "transfer",
                            Quantity = quantity,
                            StorageId = destination.StorageId,
                            AreaId = destination.AreaId,
                            TransferGroupId = transferGroupId
                        }
                    };

                    result = SparePartTransactionService.Instance.AddRange(transferTransactions);

                    break;

                case "盤點":

                    transaction.TransactionType = "check";
                    transaction.Quantity = quantity;
                    transaction.StorageId = source.StorageId;
                    transaction.AreaId = source.AreaId;

                    result = SparePartTransactionService.Instance.Add(transaction);

                    break;
                default:
                    break;
            }

            if (result)
            {
                Close();
            }
            else
            {
                SparePartMessage.MsgErrorDB();
            }
        }

        public sealed class WarehousePosition
        {
            public WarehousePosition(SparePartStorage storage, AreaPosition area, SparePartMaterial material, bool warehouseCheck)
            {
                StorageId = storage.Id;
                AreaId = area.Id == 0 ? (int?)null : area.Id;
                DisplayName = storage.DisplayName + "／" + (warehouseCheck && !AreaId.HasValue ? "全庫盤點" : area.Name);
                Quantity = warehouseCheck && !AreaId.HasValue
                    ? (StorageId == 1 ? material.QuantityInMachine : material.QuantityInStorage)
                    : area.Quantity;
            }

            public string Key => $"{StorageId}:{AreaId ?? 0}";
            public int StorageId { get; }
            public int? AreaId { get; }
            public string DisplayName { get; }
            public double Quantity { get; }
        }
    }
}
