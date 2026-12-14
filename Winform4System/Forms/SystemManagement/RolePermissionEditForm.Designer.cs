using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Columns;
using DevExpress.XtraLayout;
using System.Windows.Forms;

namespace Winform4System.Forms.SystemManagement
{
    partial class RolePermissionEditForm
    {
        private System.ComponentModel.IContainer components;
        private DevExpress.XtraBars.BarManager barManager;
        private DevExpress.XtraBars.Bar barTools;
        private DevExpress.XtraBars.BarButtonItem btnSave, btnCancel;
        private DevExpress.XtraBars.BarDockControl barDockControlTop, barDockControlBottom, barDockControlLeft, barDockControlRight;
        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutTabs, layoutGeneral;
        private DevExpress.XtraTab.XtraTabControl tabControl;
        private DevExpress.XtraTab.XtraTabPage tabMatrix, tabGroups, tabUsers;
        private DevExpress.XtraLayout.LayoutControl generalLayout, matrixLayout, groupsLayout, usersLayout;
        private DevExpress.XtraLayout.LayoutControlGroup generalRoot, matrixRoot, groupsRoot, usersRoot;
        private DevExpress.XtraLayout.LayoutControlItem layoutCode, layoutName, layoutSystem, layoutDescription, layoutMatrix, layoutGroups, layoutUsers;
        private DevExpress.XtraEditors.TextEdit txbCode, txbName, txbDescription;
        private DevExpress.XtraEditors.LabelControl lblSystemRole;
        private TreeList treeMatrix;
        private DevExpress.XtraGrid.GridControl gridGroups, gridUsers;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit permissionEditor;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit unavailablePermissionEditor;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewGroups, gridViewUsers;
        private TreeListColumn colFunctionName, colFunctionCode, colAccess, colView, colCreate, colUpdate, colDelete, colApprove, colExport, colAdmin;
        private DevExpress.XtraGrid.Columns.GridColumn colGroupCode, colGroupName, colGroupActive, colUserId, colUserTW, colUserVN, colUserActive;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            treeMatrix = new TreeList();
            permissionEditor = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            unavailablePermissionEditor = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            barManager = new DevExpress.XtraBars.BarManager(components); barTools = new DevExpress.XtraBars.Bar(); btnSave = new DevExpress.XtraBars.BarButtonItem(); btnCancel = new DevExpress.XtraBars.BarButtonItem(); barDockControlTop = new DevExpress.XtraBars.BarDockControl(); barDockControlBottom = new DevExpress.XtraBars.BarDockControl(); barDockControlLeft = new DevExpress.XtraBars.BarDockControl(); barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            layoutControl = new DevExpress.XtraLayout.LayoutControl(); Root = new DevExpress.XtraLayout.LayoutControlGroup(); layoutTabs = new DevExpress.XtraLayout.LayoutControlItem(); layoutGeneral = new DevExpress.XtraLayout.LayoutControlItem(); tabControl = new DevExpress.XtraTab.XtraTabControl(); tabMatrix = new DevExpress.XtraTab.XtraTabPage(); tabGroups = new DevExpress.XtraTab.XtraTabPage(); tabUsers = new DevExpress.XtraTab.XtraTabPage();
            generalLayout = new DevExpress.XtraLayout.LayoutControl(); matrixLayout = new DevExpress.XtraLayout.LayoutControl(); groupsLayout = new DevExpress.XtraLayout.LayoutControl(); usersLayout = new DevExpress.XtraLayout.LayoutControl(); generalRoot = new DevExpress.XtraLayout.LayoutControlGroup(); matrixRoot = new DevExpress.XtraLayout.LayoutControlGroup(); groupsRoot = new DevExpress.XtraLayout.LayoutControlGroup(); usersRoot = new DevExpress.XtraLayout.LayoutControlGroup(); layoutCode = new DevExpress.XtraLayout.LayoutControlItem(); layoutName = new DevExpress.XtraLayout.LayoutControlItem(); layoutSystem = new DevExpress.XtraLayout.LayoutControlItem(); layoutDescription = new DevExpress.XtraLayout.LayoutControlItem(); layoutMatrix = new DevExpress.XtraLayout.LayoutControlItem(); layoutGroups = new DevExpress.XtraLayout.LayoutControlItem(); layoutUsers = new DevExpress.XtraLayout.LayoutControlItem();
            txbCode = new DevExpress.XtraEditors.TextEdit(); txbName = new DevExpress.XtraEditors.TextEdit(); lblSystemRole = new DevExpress.XtraEditors.LabelControl(); txbDescription = new DevExpress.XtraEditors.TextEdit(); gridGroups = new DevExpress.XtraGrid.GridControl(); gridUsers = new DevExpress.XtraGrid.GridControl(); gridViewGroups = new DevExpress.XtraGrid.Views.Grid.GridView(); gridViewUsers = new DevExpress.XtraGrid.Views.Grid.GridView();
            colFunctionName = new TreeListColumn();
            colFunctionCode = new TreeListColumn();
            colAccess = new TreeListColumn();
            colView = new TreeListColumn();
            colCreate = new TreeListColumn();
            colUpdate = new TreeListColumn();
            colDelete = new TreeListColumn();
            colApprove = new TreeListColumn();
            colExport = new TreeListColumn();
            colAdmin = new TreeListColumn();
            colGroupCode = new DevExpress.XtraGrid.Columns.GridColumn(); colGroupName = new DevExpress.XtraGrid.Columns.GridColumn(); colGroupActive = new DevExpress.XtraGrid.Columns.GridColumn(); colUserId = new DevExpress.XtraGrid.Columns.GridColumn(); colUserTW = new DevExpress.XtraGrid.Columns.GridColumn(); colUserVN = new DevExpress.XtraGrid.Columns.GridColumn(); colUserActive = new DevExpress.XtraGrid.Columns.GridColumn();
            BeginInitialize();

            barManager.Bars.AddRange(new[] { barTools }); barManager.DockControls.Add(barDockControlTop); barManager.DockControls.Add(barDockControlBottom); barManager.DockControls.Add(barDockControlLeft); barManager.DockControls.Add(barDockControlRight); barManager.Form = this; barManager.Items.AddRange(new DevExpress.XtraBars.BarItem[] { btnSave, btnCancel }); barManager.MainMenu = barTools; barManager.MaxItemId = 2;
            barTools.BarName = "角色與權限工具列"; barTools.DockStyle = DevExpress.XtraBars.BarDockStyle.Top; barTools.LinksPersistInfo.AddRange(new[] { new DevExpress.XtraBars.LinkPersistInfo(btnSave), new DevExpress.XtraBars.LinkPersistInfo(btnCancel) }); barTools.OptionsBar.AllowQuickCustomization = false; barTools.OptionsBar.DrawDragBorder = false; barTools.OptionsBar.UseWholeRow = true; BarStyle(barTools);
            btnSave.Caption = "儲存"; btnSave.Id = 0; btnSave.ImageOptions.SvgImage = Winform4System.Helpers.SvgIconCatalog.Confirm; btnSave.ImageOptions.SvgImageSize = new System.Drawing.Size(32, 32); btnSave.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph; btnSave.ItemClick += btnSave_ItemClick;
            btnCancel.Caption = "取消"; btnCancel.Id = 1; btnCancel.ImageOptions.SvgImage = Winform4System.Helpers.SvgIconCatalog.Cancel; btnCancel.ImageOptions.SvgImageSize = new System.Drawing.Size(32, 32); btnCancel.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph; btnCancel.ItemClick += btnCancel_ItemClick;
            barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top; barDockControlTop.Manager = barManager; barDockControlTop.Size = new System.Drawing.Size(1200, 49); barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom; barDockControlBottom.Manager = barManager; barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left; barDockControlLeft.Manager = barManager; barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right; barDockControlRight.Manager = barManager;

            layoutControl.AllowCustomization = false; layoutControl.Controls.Add(tabControl); layoutControl.Controls.Add(generalLayout); layoutControl.Dock = System.Windows.Forms.DockStyle.Fill; layoutControl.Location = new System.Drawing.Point(0, 49); layoutControl.Root = Root; layoutControl.Size = new System.Drawing.Size(1200, 751);
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True; Root.GroupBordersVisible = false; Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutGeneral, layoutTabs }); Root.Size = new System.Drawing.Size(1200, 751); layoutTabs.Control = tabControl; layoutTabs.Location = new System.Drawing.Point(0, 0); layoutTabs.Size = new System.Drawing.Size(1180, 731); layoutTabs.TextVisible = false;

            tabControl.AppearancePage.Header.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F); tabControl.AppearancePage.Header.ForeColor = System.Drawing.Color.Black; tabControl.AppearancePage.Header.Options.UseFont = true; tabControl.AppearancePage.Header.Options.UseForeColor = true; tabControl.AppearancePage.HeaderActive.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F, System.Drawing.FontStyle.Bold); tabControl.AppearancePage.HeaderActive.Options.UseFont = true; tabControl.Location = new System.Drawing.Point(12, 12); tabControl.SelectedTabPage = tabMatrix; tabControl.Size = new System.Drawing.Size(1176, 727); tabControl.TabPages.AddRange(new[] { tabMatrix, tabGroups, tabUsers });
            ConfigureTab(tabMatrix, matrixLayout, "權限矩陣", 1174, 686); ConfigureTab(tabGroups, groupsLayout, "受影響群組", 1174, 686); ConfigureTab(tabUsers, usersLayout, "受影響人員", 1174, 686);

            generalLayout.Controls.AddRange(new Control[] { txbCode, txbName, lblSystemRole, txbDescription });
            Editor(txbCode);
            Editor(txbName);
            Editor(txbDescription);
            lblSystemRole.Text = "系統角色：否";
            lblSystemRole.Appearance.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F);
            lblSystemRole.Appearance.ForeColor = System.Drawing.Color.Black;
            lblSystemRole.Appearance.Options.UseFont = true;
            lblSystemRole.Appearance.Options.UseForeColor = true;

            ConfigureLayout(generalLayout, generalRoot, 1076, 92);
            generalRoot.LayoutMode = DevExpress.XtraLayout.Utils.LayoutMode.Table;
            generalRoot.OptionsTableLayoutGroup.ColumnDefinitions.AddRange(new[]
            {
                new ColumnDefinition { SizeType = SizeType.Percent, Width = 45 },
                new ColumnDefinition { SizeType = SizeType.Percent, Width = 55 },
                new ColumnDefinition { SizeType = SizeType.Absolute, Width = 136 }
            });
            generalRoot.OptionsTableLayoutGroup.RowDefinitions.AddRange(new[]
            {
                new RowDefinition { SizeType = SizeType.Percent, Height = 50 },
                new RowDefinition { SizeType = SizeType.Percent, Height = 50 }
            });
            generalRoot.Items.AddRange(new BaseLayoutItem[] { layoutCode, layoutName, layoutSystem, layoutDescription });
            Item(layoutCode, txbCode, "角色代碼", 0, 0);
            Item(layoutName, txbName, "角色名稱", 1, 0);
            Item(layoutSystem, lblSystemRole, "", 2, 0);
            layoutSystem.ContentVertAlignment = DevExpress.Utils.VertAlignment.Center;
            Item(layoutDescription, txbDescription, "角色說明", 0, 1);
            layoutDescription.OptionsTableLayoutItem.ColumnSpan = 3;
            txbCode.TabIndex = 0;
            txbName.TabIndex = 1;
            txbDescription.TabIndex = 2;

            ConfigureLayout(matrixLayout, matrixRoot, 1174, 686); matrixLayout.Controls.Add(treeMatrix); matrixRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutMatrix }); FullItem(layoutMatrix, treeMatrix, 1154, 666);
            permissionEditor.AllowGrayed = false;
            unavailablePermissionEditor.ReadOnly = true;
            unavailablePermissionEditor.NullText = string.Empty;
            treeMatrix.Name = "treeMatrix";
            treeMatrix.KeyFieldName = "FunctionId";
            treeMatrix.ParentFieldName = "ParentFunctionId";
            treeMatrix.RootValue = null;
            treeMatrix.OptionsFilter.ExpandNodesOnFiltering = true;
            treeMatrix.OptionsView.AutoWidth = false;
            treeMatrix.OptionsView.EnableAppearanceOddRow = true;
            treeMatrix.OptionsView.ShowAutoFilterRow = true;
            treeMatrix.OptionsView.ShowTreeLines = DevExpress.Utils.DefaultBoolean.True;
            treeMatrix.Appearance.HeaderPanel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F);
            treeMatrix.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            treeMatrix.Appearance.HeaderPanel.Options.UseFont = true;
            treeMatrix.Appearance.HeaderPanel.Options.UseForeColor = true;
            treeMatrix.Appearance.HeaderPanel.Options.UseTextOptions = true;
            treeMatrix.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            treeMatrix.Appearance.Row.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            treeMatrix.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            treeMatrix.Appearance.Row.Options.UseFont = true;
            treeMatrix.Appearance.Row.Options.UseForeColor = true;
            treeMatrix.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { permissionEditor, unavailablePermissionEditor });
            treeMatrix.Columns.AddRange(new[] { colFunctionName, colFunctionCode, colAccess, colView, colCreate, colUpdate, colDelete, colApprove, colExport, colAdmin });
            MatrixColumn(colFunctionName, "FunctionName", "功能名稱", 250, 0);
            colFunctionName.Fixed = FixedStyle.Left;
            MatrixColumn(colFunctionCode, "FunctionCode", "功能代碼", 230, 1);
            MatrixColumn(colAccess, "Access", "存取", 70, 2, permissionEditor);
            MatrixColumn(colView, "View", "檢視", 70, 3, permissionEditor);
            MatrixColumn(colCreate, "Create", "新增", 70, 4, permissionEditor);
            MatrixColumn(colUpdate, "Update", "修改", 70, 5, permissionEditor);
            MatrixColumn(colDelete, "Delete", "刪除", 70, 6, permissionEditor);
            MatrixColumn(colApprove, "Approve", "核准", 70, 7, permissionEditor);
            MatrixColumn(colExport, "Export", "匯出", 70, 8, permissionEditor);
            MatrixColumn(colAdmin, "Admin", "管理", 70, 9, permissionEditor);
            treeMatrix.CustomNodeCellEdit += treeMatrix_CustomNodeCellEdit;
            treeMatrix.ShowingEditor += treeMatrix_ShowingEditor;

            ConfigureLayout(groupsLayout, groupsRoot, 1174, 686); groupsLayout.Controls.Add(gridGroups); groupsRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutGroups }); FullItem(layoutGroups, gridGroups, 1154, 666);
            gridGroups.MainView = gridViewGroups; gridGroups.ViewCollection.Add(gridViewGroups); GridStyle(gridViewGroups, false); gridViewGroups.Columns.AddRange(new[] { colGroupCode, colGroupName, colGroupActive }); Column(colGroupCode, "GroupCode", "群組代碼", 260, 0); Column(colGroupName, "GroupName", "群組名稱", 360, 1); Column(colGroupActive, "IsActive", "啟用", 100, 2);

            ConfigureLayout(usersLayout, usersRoot, 1174, 686); usersLayout.Controls.Add(gridUsers); usersRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutUsers }); FullItem(layoutUsers, gridUsers, 1154, 666);
            gridUsers.MainView = gridViewUsers; gridUsers.ViewCollection.Add(gridViewUsers); GridStyle(gridViewUsers, false); gridViewUsers.Columns.AddRange(new[] { colUserId, colUserTW, colUserVN, colUserActive }); Column(colUserId, "UserId", "人員編號", 160, 0); Column(colUserTW, "DisplayNameTW", "中文姓名", 220, 1); Column(colUserVN, "DisplayNameVN", "越文姓名", 280, 2); Column(colUserActive, "IsAccountActive", "帳號啟用", 120, 3);

            Controls.Add(layoutControl); Controls.Add(barDockControlLeft); Controls.Add(barDockControlRight); Controls.Add(barDockControlBottom); Controls.Add(barDockControlTop); AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F); AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; ClientSize = new System.Drawing.Size(1100, 640); MinimumSize = new System.Drawing.Size(960, 560); StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; Text = "角色與權限"; IconOptions.Icon = Winform4System.Properties.Resources.AppIcon;
            Root.Size = new System.Drawing.Size(1100, 591);
            generalLayout.Dock = System.Windows.Forms.DockStyle.None;
            layoutGeneral.Name = "layoutGeneral"; layoutGeneral.Control = generalLayout; layoutGeneral.TextVisible = false;
            layoutGeneral.Location = new System.Drawing.Point(0, 0); layoutGeneral.Size = new System.Drawing.Size(1080, 96);
            layoutGeneral.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutGeneral.MinSize = new System.Drawing.Size(200, 96); layoutGeneral.MaxSize = new System.Drawing.Size(0, 96);
            layoutTabs.Location = new System.Drawing.Point(0, 96); layoutTabs.Size = new System.Drawing.Size(1080, 475);
            generalLayout.TabIndex = 0; tabControl.TabIndex = 1;
            EndInitialize();
        }

        private void BeginInitialize()
        {
            ((System.ComponentModel.ISupportInitialize)barManager).BeginInit(); ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit(); layoutControl.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)Root).BeginInit(); ((System.ComponentModel.ISupportInitialize)layoutTabs).BeginInit(); ((System.ComponentModel.ISupportInitialize)tabControl).BeginInit(); tabControl.SuspendLayout(); tabMatrix.SuspendLayout(); tabGroups.SuspendLayout(); tabUsers.SuspendLayout();
            foreach (DevExpress.XtraLayout.LayoutControl layout in new[] { generalLayout, matrixLayout, groupsLayout, usersLayout }) { ((System.ComponentModel.ISupportInitialize)layout).BeginInit(); layout.SuspendLayout(); }
            foreach (DevExpress.XtraLayout.LayoutControlGroup group in new[] { generalRoot, matrixRoot, groupsRoot, usersRoot }) ((System.ComponentModel.ISupportInitialize)group).BeginInit();
            foreach (DevExpress.XtraLayout.BaseLayoutItem item in new DevExpress.XtraLayout.BaseLayoutItem[] { layoutCode, layoutName, layoutSystem, layoutDescription, layoutMatrix, layoutGroups, layoutUsers }) ((System.ComponentModel.ISupportInitialize)item).BeginInit();
            ((System.ComponentModel.ISupportInitialize)treeMatrix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)permissionEditor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)unavailablePermissionEditor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txbCode.Properties).BeginInit(); ((System.ComponentModel.ISupportInitialize)txbName.Properties).BeginInit(); ((System.ComponentModel.ISupportInitialize)txbDescription.Properties).BeginInit(); ((System.ComponentModel.ISupportInitialize)gridGroups).BeginInit(); ((System.ComponentModel.ISupportInitialize)gridViewGroups).BeginInit(); ((System.ComponentModel.ISupportInitialize)gridUsers).BeginInit(); ((System.ComponentModel.ISupportInitialize)gridViewUsers).BeginInit(); SuspendLayout();
        }

        private void EndInitialize()
        {
            ((System.ComponentModel.ISupportInitialize)barManager).EndInit(); ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit(); layoutControl.ResumeLayout(false); ((System.ComponentModel.ISupportInitialize)Root).EndInit(); ((System.ComponentModel.ISupportInitialize)layoutTabs).EndInit(); ((System.ComponentModel.ISupportInitialize)tabControl).EndInit(); tabControl.ResumeLayout(false); tabMatrix.ResumeLayout(false); tabGroups.ResumeLayout(false); tabUsers.ResumeLayout(false);
            foreach (DevExpress.XtraLayout.LayoutControl layout in new[] { generalLayout, matrixLayout, groupsLayout, usersLayout }) { ((System.ComponentModel.ISupportInitialize)layout).EndInit(); layout.ResumeLayout(false); }
            foreach (DevExpress.XtraLayout.LayoutControlGroup group in new[] { generalRoot, matrixRoot, groupsRoot, usersRoot }) ((System.ComponentModel.ISupportInitialize)group).EndInit();
            foreach (DevExpress.XtraLayout.BaseLayoutItem item in new DevExpress.XtraLayout.BaseLayoutItem[] { layoutCode, layoutName, layoutSystem, layoutDescription, layoutMatrix, layoutGroups, layoutUsers }) ((System.ComponentModel.ISupportInitialize)item).EndInit();
            ((System.ComponentModel.ISupportInitialize)permissionEditor).EndInit();
            ((System.ComponentModel.ISupportInitialize)unavailablePermissionEditor).EndInit();
            ((System.ComponentModel.ISupportInitialize)treeMatrix).EndInit();
            ((System.ComponentModel.ISupportInitialize)txbCode.Properties).EndInit(); ((System.ComponentModel.ISupportInitialize)txbName.Properties).EndInit(); ((System.ComponentModel.ISupportInitialize)txbDescription.Properties).EndInit(); ((System.ComponentModel.ISupportInitialize)gridGroups).EndInit(); ((System.ComponentModel.ISupportInitialize)gridViewGroups).EndInit(); ((System.ComponentModel.ISupportInitialize)gridUsers).EndInit(); ((System.ComponentModel.ISupportInitialize)gridViewUsers).EndInit(); ResumeLayout(false); PerformLayout();
        }

        private static void ConfigureTab(DevExpress.XtraTab.XtraTabPage page, System.Windows.Forms.Control content, string caption, int width, int height) { page.Controls.Add(content); page.Text = caption; page.Size = new System.Drawing.Size(width, height); }
        private static void ConfigureLayout(DevExpress.XtraLayout.LayoutControl layout, DevExpress.XtraLayout.LayoutControlGroup root, int width, int height) { layout.AllowCustomization = false; layout.Dock = System.Windows.Forms.DockStyle.Fill; layout.Root = root; layout.Size = new System.Drawing.Size(width, height); root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True; root.GroupBordersVisible = false; root.Size = new System.Drawing.Size(width, height); }
        private static void FullItem(DevExpress.XtraLayout.LayoutControlItem item, System.Windows.Forms.Control control, int width, int height) { item.Control = control; item.Location = new System.Drawing.Point(0, 0); item.Size = new System.Drawing.Size(width, height); item.TextVisible = false; }
        private static void BarStyle(DevExpress.XtraBars.Bar bar) { bar.BarAppearance.Disabled.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F); bar.BarAppearance.Disabled.Options.UseFont = true; bar.BarAppearance.Normal.Font = bar.BarAppearance.Hovered.Font = bar.BarAppearance.Pressed.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F); bar.BarAppearance.Normal.ForeColor = bar.BarAppearance.Hovered.ForeColor = bar.BarAppearance.Pressed.ForeColor = System.Drawing.Color.Black; bar.BarAppearance.Normal.Options.UseFont = bar.BarAppearance.Hovered.Options.UseFont = bar.BarAppearance.Pressed.Options.UseFont = true; bar.BarAppearance.Normal.Options.UseForeColor = bar.BarAppearance.Hovered.Options.UseForeColor = bar.BarAppearance.Pressed.Options.UseForeColor = true; }
        private static void Editor(DevExpress.XtraEditors.BaseEdit editor) { editor.Properties.Appearance.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F); editor.Properties.Appearance.ForeColor = System.Drawing.Color.Black; editor.Properties.Appearance.Options.UseFont = true; editor.Properties.Appearance.Options.UseForeColor = true; }
        private static void GridStyle(DevExpress.XtraGrid.Views.Grid.GridView view, bool editable) { view.OptionsBehavior.Editable = editable; view.OptionsSelection.EnableAppearanceFocusedCell = editable; view.OptionsView.ColumnAutoWidth = false; view.OptionsView.EnableAppearanceOddRow = true; view.OptionsView.ShowAutoFilterRow = true; view.OptionsView.ShowGroupPanel = false; view.Appearance.HeaderPanel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F); view.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black; view.Appearance.HeaderPanel.Options.UseFont = true; view.Appearance.HeaderPanel.Options.UseForeColor = true; view.Appearance.HeaderPanel.Options.UseTextOptions = true; view.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center; view.Appearance.Row.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F); view.Appearance.Row.ForeColor = System.Drawing.Color.Black; view.Appearance.Row.Options.UseFont = true; view.Appearance.Row.Options.UseForeColor = true; }
        private static void MatrixColumn(TreeListColumn column, string field, string caption, int width, int index,
            DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit editor = null)
        {
            column.Name = "col" + field;
            column.FieldName = field;
            column.Caption = caption;
            column.Width = width;
            column.VisibleIndex = index;
            column.ColumnEdit = editor;
            column.OptionsColumn.AllowEdit = editor != null;
        }
        private static void Column(DevExpress.XtraGrid.Columns.GridColumn column, string field, string caption, int width, int index) { column.FieldName = field; column.Caption = caption; column.Width = width; column.Visible = true; column.VisibleIndex = index; }
        private static void Item(LayoutControlItem item, Control control, string text, int column, int row)
        {
            item.Control = control;
            item.Text = text;
            item.TextVisible = !string.IsNullOrEmpty(text);
            item.OptionsTableLayoutItem.ColumnIndex = column;
            item.OptionsTableLayoutItem.RowIndex = row;
            item.AppearanceItemCaption.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14.25F);
            item.AppearanceItemCaption.ForeColor = System.Drawing.Color.Black;
            item.AppearanceItemCaption.Options.UseFont = true;
            item.AppearanceItemCaption.Options.UseForeColor = true;
            item.TextSize = new System.Drawing.Size(115, 24);
        }
    }
}
