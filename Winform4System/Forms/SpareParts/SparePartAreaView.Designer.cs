using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using Winform4System.Helpers;

namespace Winform4System.Forms.SpareParts
{
    partial class SparePartAreaView
    {
        private IContainer components;
        private BarManager barManager;
        private Bar toolbar;
        private BarButtonItem addAreaButton, reloadButton;
        private BarEditItem departmentFilter;
        private RepositoryItemLookUpEdit departmentEditor;
        private BarDockControl dockTop, dockBottom, dockLeft, dockRight;
        private LayoutControl layout;
        private LayoutControlGroup root;
        private LayoutControlItem areaItem;
        private GridControl areaGrid;
        private GridView areaView;
        private GridColumn areaNameColumn;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            barManager = new BarManager(components);
            toolbar = new Bar();
            addAreaButton = new BarButtonItem();
            reloadButton = new BarButtonItem();
            departmentFilter = new BarEditItem();
            departmentEditor = new RepositoryItemLookUpEdit();
            dockTop = new BarDockControl();
            dockBottom = new BarDockControl();
            dockLeft = new BarDockControl();
            dockRight = new BarDockControl();
            layout = new LayoutControl();
            root = new LayoutControlGroup();
            areaGrid = new GridControl();
            areaView = new GridView(areaGrid);
            areaItem = new LayoutControlItem();
            areaNameColumn = new GridColumn();

            ((ISupportInitialize)barManager).BeginInit();
            ((ISupportInitialize)departmentEditor).BeginInit();
            ((ISupportInitialize)layout).BeginInit();
            ((ISupportInitialize)root).BeginInit();
            SuspendLayout();
            barManager.Form = this;
            barManager.Bars.Add(toolbar);
            barManager.MainMenu = toolbar;
            barManager.DockControls.Add(dockTop);
            barManager.DockControls.Add(dockBottom);
            barManager.DockControls.Add(dockLeft);
            barManager.DockControls.Add(dockRight);
            barManager.Items.AddRange(new BarItem[] { departmentFilter, addAreaButton, reloadButton });
            barManager.RepositoryItems.Add(departmentEditor);
            barManager.MaxItemId = 3;
            dockTop.Dock = DockStyle.Top;
            dockBottom.Dock = DockStyle.Bottom;
            dockLeft.Dock = DockStyle.Left;
            dockRight.Dock = DockStyle.Right;
            dockTop.Manager = dockBottom.Manager = dockLeft.Manager = dockRight.Manager = barManager;
            toolbar.DockStyle = BarDockStyle.Top;
            toolbar.OptionsBar.UseWholeRow = true;
            toolbar.OptionsBar.AllowQuickCustomization = false;
            toolbar.OptionsBar.DrawDragBorder = false;
            toolbar.BarAppearance.Normal.Font = new Font("Microsoft JhengHei UI", 14.25F);
            toolbar.BarAppearance.Normal.ForeColor = Color.Black;
            toolbar.BarAppearance.Normal.Options.UseFont = true;
            toolbar.BarAppearance.Normal.Options.UseForeColor = true;
            toolbar.BarAppearance.Hovered.Assign(toolbar.BarAppearance.Normal);
            toolbar.BarAppearance.Pressed.Assign(toolbar.BarAppearance.Normal);
            toolbar.BarAppearance.Disabled.Font = new Font("Microsoft JhengHei UI", 12F);
            toolbar.BarAppearance.Disabled.Options.UseFont = true;
            ConfigureButton(addAreaButton, 0, "新增區域", SvgIconCatalog.Add, AddAreaClicked);
            ConfigureButton(reloadButton, 1, "重新載入", SvgIconCatalog.Refresh, ReloadClicked);
            departmentFilter.Id = 2;
            departmentFilter.Name = "departmentFilter";
            departmentFilter.Caption = "部門";
            departmentFilter.Edit = departmentEditor;
            departmentFilter.PaintStyle = BarItemPaintStyle.CaptionGlyph;
            departmentFilter.ImageOptions.SvgImage = SvgIconCatalog.Department;
            departmentFilter.ImageOptions.SvgImageSize = new Size(32, 32);
            departmentFilter.EditValueChanged += FilterChanged;
            departmentEditor.DisplayMember = "DisplayName";
            departmentEditor.ValueMember = "Id";
            departmentEditor.NullText = "請選擇部門";
            departmentEditor.TextEditStyle = TextEditStyles.DisableTextEditor;
            departmentEditor.Appearance.Font = toolbar.BarAppearance.Normal.Font;
            departmentEditor.Appearance.Options.UseFont = true;
            departmentEditor.AppearanceDropDown.Font = toolbar.BarAppearance.Normal.Font;
            departmentEditor.AppearanceDropDown.Options.UseFont = true;
            departmentEditor.Columns.Add(new LookUpColumnInfo("Id", "代碼", 80));
            departmentEditor.Columns.Add(new LookUpColumnInfo("DisplayName", "部門", 220));
            toolbar.LinksPersistInfo.AddRange(new[]
            {
                new LinkPersistInfo(BarLinkUserDefines.Width, departmentFilter, "", false, true, true, 260),
                new LinkPersistInfo(addAreaButton),
                new LinkPersistInfo(reloadButton)
            });

            layout.Dock = DockStyle.Fill;
            layout.Root = root;
            layout.Controls.Add(areaGrid);
            root.EnableIndentsWithoutBorders = DefaultBoolean.True;
            root.GroupBordersVisible = false;
            root.Size = new Size(1200, 672);
            root.Items.AddRange(new BaseLayoutItem[] { areaItem });
            areaItem.Control = areaGrid;
            areaItem.Size = new Size(1180, 652);
            areaItem.TextVisible = false;

            ConfigureGrid(areaGrid, areaView);
            ConfigureColumn(areaNameColumn, "Name", "區域名稱", 0, 280);
            areaView.Columns.Add(areaNameColumn);
            areaView.OptionsView.ShowAutoFilterRow = true;
            areaView.PopupMenuShowing += AreaMenuShowing;

            Controls.Add(layout);
            Controls.AddRange(new Control[] { dockLeft, dockRight, dockBottom, dockTop });
            Name = "SparePartAreaView";
            Size = new Size(1200, 720);
            Load += ViewLoaded;
            ((ISupportInitialize)root).EndInit();
            ((ISupportInitialize)layout).EndInit();
            ((ISupportInitialize)departmentEditor).EndInit();
            ((ISupportInitialize)barManager).EndInit();
            ResumeLayout(false);
        }

        private static void ConfigureButton(BarButtonItem button, int id, string caption,
            DevExpress.Utils.Svg.SvgImage icon, ItemClickEventHandler handler)
        {
            button.Id = id;
            button.Caption = caption;
            button.PaintStyle = BarItemPaintStyle.CaptionGlyph;
            button.ImageOptions.SvgImage = icon;
            button.ImageOptions.SvgImageSize = new Size(32, 32);
            button.ItemClick += handler;
        }

        private static void ConfigureGrid(GridControl grid, GridView view)
        {
            grid.MainView = view;
            view.OptionsBehavior.Editable = false;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.OptionsView.ShowGroupPanel = false;
            view.Appearance.HeaderPanel.Font = new Font("Microsoft JhengHei UI", 14.25F);
            view.Appearance.HeaderPanel.Options.UseFont = true;
            view.Appearance.Row.Font = new Font("Microsoft JhengHei UI", 12F);
            view.Appearance.Row.Options.UseFont = true;
        }

        private static void ConfigureColumn(GridColumn column, string field, string caption, int index, int width)
        {
            column.FieldName = field;
            column.Caption = caption;
            column.Visible = true;
            column.VisibleIndex = index;
            column.Width = width;
        }
    }
}
