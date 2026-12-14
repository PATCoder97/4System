using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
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
        private BarDockControl dockTop, dockBottom, dockLeft, dockRight;
        private LayoutControl layout;
        private LayoutControlGroup root;
        private LayoutControlItem departmentItem, storageItem, areaItem, stockItem;
        private LookUpEdit departmentEdit, storageEdit;
        private GridControl areaGrid, stockGrid;
        private GridView areaView, stockView;
        private GridColumn areaIdColumn, areaNameColumn, areaStatusColumn;
        private GridColumn materialCodeColumn, materialNameColumn, stockAreaColumn, unitColumn, quantityColumn, locationColumn;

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
            dockTop = new BarDockControl();
            dockBottom = new BarDockControl();
            dockLeft = new BarDockControl();
            dockRight = new BarDockControl();
            layout = new LayoutControl();
            root = new LayoutControlGroup();
            departmentEdit = new LookUpEdit();
            storageEdit = new LookUpEdit();
            areaGrid = new GridControl();
            stockGrid = new GridControl();
            areaView = new GridView(areaGrid);
            stockView = new GridView(stockGrid);
            departmentItem = new LayoutControlItem();
            storageItem = new LayoutControlItem();
            areaItem = new LayoutControlItem();
            stockItem = new LayoutControlItem();
            areaIdColumn = new GridColumn();
            areaNameColumn = new GridColumn();
            areaStatusColumn = new GridColumn();
            materialCodeColumn = new GridColumn();
            materialNameColumn = new GridColumn();
            stockAreaColumn = new GridColumn();
            unitColumn = new GridColumn();
            quantityColumn = new GridColumn();
            locationColumn = new GridColumn();

            ((ISupportInitialize)barManager).BeginInit();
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
            barManager.Items.AddRange(new BarItem[] { addAreaButton, reloadButton });
            barManager.MaxItemId = 2;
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
            toolbar.LinksPersistInfo.AddRange(new[] { new LinkPersistInfo(addAreaButton), new LinkPersistInfo(reloadButton) });

            layout.Dock = DockStyle.Fill;
            layout.Root = root;
            layout.Controls.AddRange(new Control[] { departmentEdit, storageEdit, areaGrid, stockGrid });
            root.EnableIndentsWithoutBorders = DefaultBoolean.True;
            root.GroupBordersVisible = false;
            root.Size = new Size(1200, 672);
            root.Items.AddRange(new BaseLayoutItem[] { departmentItem, storageItem, areaItem, stockItem });
            ConfigureLookup(departmentEdit, "Id", "請選擇部門");
            departmentEdit.Properties.Columns.Add(new LookUpColumnInfo("Id", "代碼", 80));
            departmentEdit.Properties.Columns.Add(new LookUpColumnInfo("DisplayName", "部門", 220));
            ConfigureLookup(storageEdit, "Id", "請選擇倉庫");
            storageEdit.Properties.Columns.Add(new LookUpColumnInfo("DisplayName", "倉庫", 140));
            departmentEdit.EditValueChanged += FilterChanged;
            storageEdit.EditValueChanged += FilterChanged;
            ConfigureItem(departmentItem, departmentEdit, "部門", new Point(0, 0), new Size(590, 36));
            ConfigureItem(storageItem, storageEdit, "倉庫", new Point(590, 0), new Size(590, 36));
            ConfigureItem(areaItem, areaGrid, "區域", new Point(0, 36), new Size(260, 616));
            ConfigureItem(stockItem, stockGrid, "區域庫存", new Point(260, 36), new Size(920, 616));

            ConfigureGrid(areaGrid, areaView);
            ConfigureGrid(stockGrid, stockView);
            areaIdColumn.FieldName = "Id";
            ConfigureColumn(areaNameColumn, "Name", "區域", 0, 160);
            ConfigureColumn(areaStatusColumn, "Status", "狀態", 1, 65);
            areaView.Columns.AddRange(new[] { areaIdColumn, areaNameColumn, areaStatusColumn });
            areaView.FocusedRowChanged += AreaChanged;
            areaView.PopupMenuShowing += AreaMenuShowing;
            ConfigureColumn(materialCodeColumn, "Code", "材料編號", 0, 130);
            ConfigureColumn(materialNameColumn, "DisplayName", "品名規格", 1, 290);
            ConfigureColumn(stockAreaColumn, "AreaName", "區域", 2, 125);
            ConfigureColumn(unitColumn, "Unit", "單位", 3, 60);
            ConfigureColumn(quantityColumn, "Quantity", "庫存量", 4, 95);
            ConfigureColumn(locationColumn, "Location", "料位", 5, 100);
            stockView.Columns.AddRange(new[] { materialCodeColumn, materialNameColumn, stockAreaColumn, unitColumn, quantityColumn, locationColumn });
            stockView.OptionsView.ShowAutoFilterRow = true;
            stockView.PopupMenuShowing += StockMenuShowing;

            Controls.Add(layout);
            Controls.AddRange(new Control[] { dockLeft, dockRight, dockBottom, dockTop });
            Name = "SparePartAreaView";
            Size = new Size(1200, 720);
            Load += ViewLoaded;
            ((ISupportInitialize)root).EndInit();
            ((ISupportInitialize)layout).EndInit();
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

        private static void ConfigureLookup(LookUpEdit editor, string valueMember, string prompt)
        {
            editor.Properties.DisplayMember = "DisplayName";
            editor.Properties.ValueMember = valueMember;
            editor.Properties.NullText = prompt;
            editor.Properties.Appearance.Font = new Font("Microsoft JhengHei UI", 14.25F);
            editor.Properties.Appearance.Options.UseFont = true;
            editor.Properties.AppearanceDropDown.Font = new Font("Microsoft JhengHei UI", 14.25F);
            editor.Properties.AppearanceDropDown.Options.UseFont = true;
        }

        private static void ConfigureItem(LayoutControlItem item, Control control, string caption, Point position, Size size)
        {
            item.Control = control;
            item.Text = caption;
            item.AppearanceItemCaption.Font = new Font("Microsoft JhengHei UI", 14.25F);
            item.AppearanceItemCaption.Options.UseFont = true;
            item.Location = position;
            item.Size = size;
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
