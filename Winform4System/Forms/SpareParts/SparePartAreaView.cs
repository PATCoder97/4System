using DevExpress.Utils.Menu;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Linq;
using System.Windows.Forms;
using Winform4System.Business.Services.SpareParts;
using Winform4System.Core.Security;
using Winform4System.DataAccess.Entities.SpareParts;
using Winform4System.Helpers;

namespace Winform4System.Forms.SpareParts
{
    public partial class SparePartAreaView : XtraUserControl
    {
        private const string ManagePermission = "ASSET.SPARE_PART.ADMIN";
        private readonly SparePartAreaService service = new SparePartAreaService();
        private bool loading;

        public SparePartAreaView()
        {
            InitializeComponent();
        }

        private string DepartmentCode => departmentFilter.EditValue as string;

        private void ViewLoaded(object sender, EventArgs e)
        {
            loading = true;
            var departments = SparePartHelper.GetAccessibleDepartments().Where(department => department.IsActive).ToList();
            departmentEditor.DataSource = departments;
            departmentFilter.EditValue = departments.FirstOrDefault(department =>
                department.Id == SparePartConfiguration.LoginUser?.IdDepartment)?.Id ?? departments.FirstOrDefault()?.Id;
            addAreaButton.Visibility = CurrentAuthorization.HasPermission(ManagePermission)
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

        private void Reload()
        {
            addAreaButton.Enabled = !string.IsNullOrWhiteSpace(DepartmentCode);
            try
            {
                areaGrid.DataSource = addAreaButton.Enabled
                    ? service.GetAreas(DepartmentCode).Where(area => area.IsActive).ToList()
                    : null;
            }
            catch (Exception error)
            {
                areaGrid.DataSource = null;
                ShowError(error);
            }
        }

        private void AddAreaClicked(object sender, ItemClickEventArgs e) => EditArea(null);

        private void EditArea(SparePartArea area)
        {
            string name = XtraInputBox.Show("請輸入區域名稱。", area == null ? "新增區域" : "編輯區域",
                area?.Name ?? string.Empty);
            if (string.IsNullOrWhiteSpace(name))
                return;

            try
            {
                service.SaveArea(DepartmentCode, area?.Id, name);
                Reload();
            }
            catch (Exception error) { ShowError(error); }
        }

        private void DeleteArea(SparePartArea area)
        {
            if (XtraMessageBox.Show($"確定要刪除共用區域「{area.Name}」嗎？", "刪除區域",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                service.DeleteArea(DepartmentCode, area.Id);
                Reload();
            }
            catch (Exception error) { ShowError(error); }
        }

        private void AreaMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (!CurrentAuthorization.HasPermission(ManagePermission) || e.Menu == null
                || e.MenuType != GridMenuType.Row || e.HitInfo.RowHandle < 0)
                return;
            areaView.FocusedRowHandle = e.HitInfo.RowHandle;
            if (!(areaView.GetFocusedRow() is SparePartArea area))
                return;
            e.Menu.Items.Add(new DXMenuItem("編輯區域", (_, __) => EditArea(area), SvgIconCatalog.Edit, DXMenuItemPriority.Normal));
            e.Menu.Items.Add(new DXMenuItem("刪除區域", (_, __) => DeleteArea(area), SvgIconCatalog.Delete, DXMenuItemPriority.Normal));
        }

        private static void ShowError(Exception error)
        {
            string detail = error is InvalidOperationException || error is UnauthorizedAccessException
                ? error.Message : "無法完成區域管理作業，請重新載入後再試。";
            XtraMessageBox.Show(detail, "區域管理", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
