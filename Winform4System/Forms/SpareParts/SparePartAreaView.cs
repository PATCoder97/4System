using DevExpress.Utils.Menu;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Winform4System.Business.Services.SpareParts;
using Winform4System.Core.Security;
using Winform4System.Helpers;

namespace Winform4System.Forms.SpareParts
{
    public partial class SparePartAreaView : XtraUserControl
    {
        private const string PermissionPrefix = "ASSET.SPARE_PART.";
        private readonly SparePartAreaService service = new SparePartAreaService();
        private List<AreaInventoryRow> inventory = new List<AreaInventoryRow>();
        private bool loading;

        public SparePartAreaView()
        {
            InitializeComponent();
        }

        private string DepartmentCode => departmentEdit.EditValue as string;
        private int StorageId => storageEdit.EditValue as int? ?? 0;

        private void ViewLoaded(object sender, EventArgs e)
        {
            loading = true;
            var departments = SparePartHelper.GetAccessibleDepartments().Where(department => department.IsActive).ToList();
            var storages = SparePartStorageService.Instance.GetList().Where(storage => storage.Id == 1 || storage.Id == 2).ToList();
            departmentEdit.Properties.DataSource = departments;
            storageEdit.Properties.DataSource = storages;
            departmentEdit.EditValue = departments.FirstOrDefault(department => department.Id == SparePartConfiguration.LoginUser?.IdDepartment)?.Id
                ?? departments.FirstOrDefault()?.Id;
            storageEdit.EditValue = storages.FirstOrDefault(storage => storage.Id == 2)?.Id ?? storages.FirstOrDefault()?.Id;
            addAreaButton.Visibility = CurrentAuthorization.HasPermission(PermissionPrefix + "ADMIN")
                ? BarItemVisibility.Always : BarItemVisibility.Never;
            loading = false;
            Reload();
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (!loading)
                Reload();
        }

        private void ReloadClicked(object sender, ItemClickEventArgs e) => Reload();

        private void Reload(int? selectedId = null)
        {
            if (string.IsNullOrWhiteSpace(DepartmentCode) || StorageId == 0)
            {
                areaGrid.DataSource = null;
                stockGrid.DataSource = null;
                addAreaButton.Enabled = false;
                return;
            }

            try
            {
                loading = true;
                addAreaButton.Enabled = true;
                int previousSelection = selectedId ?? (areaView.GetFocusedRow() as AreaChoice)?.Id ?? -1;
                var choices = new List<AreaChoice> { new AreaChoice(-1, "全部區域", true), new AreaChoice(0, "未分區", true) };
                choices.AddRange(service.GetAreas(DepartmentCode, StorageId)
                    .Select(area => new AreaChoice(area.Id, area.Name, area.IsActive)));
                inventory = service.GetInventory(DepartmentCode, StorageId);
                areaGrid.DataSource = choices;
                int handle = areaView.LocateByValue(nameof(AreaChoice.Id), previousSelection);
                areaView.FocusedRowHandle = handle >= 0 ? handle : 0;
                ShowSelectedStock();
            }
            catch (Exception error)
            {
                areaGrid.DataSource = null;
                stockGrid.DataSource = null;
                ShowError(error);
            }
            finally { loading = false; }
        }

        private void AreaChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (!loading)
                ShowSelectedStock();
        }

        private void ShowSelectedStock()
        {
            int areaId = (areaView.GetFocusedRow() as AreaChoice)?.Id ?? -1;
            stockGrid.DataSource = inventory.Where(row => areaId < 0 || (row.AreaId ?? 0) == areaId).ToList();
        }

        private void AddAreaClicked(object sender, ItemClickEventArgs e) => EditArea(null);

        private void EditArea(AreaChoice area)
        {
            string name = XtraInputBox.Show(area == null ? "請輸入區域名稱。" : "請輸入新的區域名稱。",
                area == null ? "新增區域" : "編輯區域", area?.Name ?? string.Empty);
            if (string.IsNullOrWhiteSpace(name))
                return;
            SaveArea(area, name, area?.IsActive ?? true);
        }

        private void SaveArea(AreaChoice area, string name, bool active)
        {
            try
            {
                service.SaveArea(DepartmentCode, StorageId, area?.Id, name, active);
                Reload(area?.Id);
            }
            catch (Exception error) { ShowError(error); }
        }

        private void AreaMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (!CurrentAuthorization.HasPermission(PermissionPrefix + "ADMIN") || e.Menu == null
                || e.MenuType != GridMenuType.Row || e.HitInfo.RowHandle < 0)
                return;
            areaView.FocusedRowHandle = e.HitInfo.RowHandle;
            var area = (AreaChoice)areaView.GetFocusedRow();
            if (area.Id <= 0)
                return;

            e.Menu.Items.Add(new DXMenuItem("編輯區域", (_, __) => EditArea(area)));
            string caption = area.IsActive ? "停用區域" : "啟用區域";
            e.Menu.Items.Add(new DXMenuItem(caption, (_, __) =>
            {
                if (XtraMessageBox.Show($"確定要{caption}「{area.Name}」嗎？", caption,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    SaveArea(area, area.Name, !area.IsActive);
            }));
        }

        private void StockMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (e.Menu == null || e.MenuType != GridMenuType.Row || e.HitInfo.RowHandle < 0
                || !CurrentAuthorization.HasPermission(PermissionPrefix + "CREATE")
                || !CurrentAuthorization.HasPermission(PermissionPrefix + "UPDATE"))
                return;
            stockView.FocusedRowHandle = e.HitInfo.RowHandle;
            var row = (AreaInventoryRow)stockView.GetFocusedRow();
            if (!row.IsMaterialActive)
                return;
            foreach (string operation in StorageId == 2
                ? new[] { "收貨", "領用", "轉庫", "盤點" }
                : new[] { "調撥", "領用", "轉庫", "盤點" })
            {
                e.Menu.Items.Add(new DXMenuItem(operation, (_, __) =>
                {
                    using (var form = new SparePartTransactionForm
                    {
                        eventInfo = operation,
                        idMaterial = row.MaterialId,
                        PreferredStorageId = StorageId,
                        PreferredAreaId = row.AreaId
                    })
                        form.ShowDialog(FindForm());
                    Reload();
                }));
            }
        }

        private static void ShowError(Exception error)
        {
            string detail = error is InvalidOperationException || error is UnauthorizedAccessException
                ? error.Message : "無法完成區域庫存作業，請重新載入後再試。";
            XtraMessageBox.Show(detail, "區域管理", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public sealed class AreaChoice
        {
            public AreaChoice(int id, string name, bool active) { Id = id; Name = name; IsActive = active; }
            public int Id { get; }
            public string Name { get; }
            public bool IsActive { get; }
            public string Status => Id <= 0 ? string.Empty : IsActive ? "啟用" : "停用";
        }
    }
}
