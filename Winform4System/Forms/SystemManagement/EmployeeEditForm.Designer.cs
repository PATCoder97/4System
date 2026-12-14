using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Winform4System.Helpers;

namespace Winform4System.Forms.SystemManagement
{
    partial class EmployeeEditForm
    {
        private IContainer components;
        private BarManager barManager;
        private Bar barTools;
        private BarButtonItem btnSave, btnCancel;
        private BarDockControl barDockControlTop, barDockControlBottom, barDockControlLeft, barDockControlRight;
        private LayoutControl layoutControl;
        private LayoutControlGroup Root, generalGroup, personalGroup, educationGroup, deviceGroup;
        private TabbedControlGroup profileTabs;
        private TextEdit txbUserId, txbDisplayNameTW, txbDisplayNameVN, txbEmail, txbPhone, txbCitizenId, txbNationality, txbPersonalPhone, txbFamilyPhone, txbHomeAddress, txbSchoolName, txbComputerName, txbIpAddress;
        private LookUpEdit cbbDepartment, cbbJobTitle, cbbActualJobTitle, cbbEducationLevel;
        private DateEdit dateHire, dateJobEffective, datePlannedResign, dateResign, dateBirth;
        private ComboBoxEdit cbbEmploymentStatus, cbbGender;
        private CheckEdit chkAccountActive;
        private LayoutControlItem layoutUserId, layoutDepartment, layoutDisplayNameTW, layoutDisplayNameVN, layoutJobTitle, layoutActualJobTitle, layoutEmail, layoutPhone, layoutHire, layoutJobEffective, layoutPlannedResign, layoutResign, layoutEmploymentStatus, layoutAccountActive;
        private LayoutControlItem layoutBirth, layoutGender, layoutCitizenId, layoutNationality, layoutPersonalPhone, layoutFamilyPhone, layoutHomeAddress;
        private LayoutControlItem layoutEducationLevel, layoutSchoolName;
        private LayoutControlItem layoutComputerName, layoutIpAddress;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            barManager = new BarManager(components);
            barTools = new Bar();
            btnSave = new BarButtonItem();
            btnCancel = new BarButtonItem();
            barDockControlTop = new BarDockControl();
            barDockControlBottom = new BarDockControl();
            barDockControlLeft = new BarDockControl();
            barDockControlRight = new BarDockControl();
            layoutControl = new LayoutControl();
            Root = new LayoutControlGroup();
            profileTabs = new TabbedControlGroup();
            generalGroup = new LayoutControlGroup();
            personalGroup = new LayoutControlGroup();
            educationGroup = new LayoutControlGroup();
            deviceGroup = new LayoutControlGroup();
            txbUserId = new TextEdit();
            layoutUserId = new LayoutControlItem();
            cbbDepartment = new LookUpEdit();
            layoutDepartment = new LayoutControlItem();
            txbDisplayNameTW = new TextEdit();
            layoutDisplayNameTW = new LayoutControlItem();
            txbDisplayNameVN = new TextEdit();
            layoutDisplayNameVN = new LayoutControlItem();
            cbbJobTitle = new LookUpEdit();
            layoutJobTitle = new LayoutControlItem();
            cbbActualJobTitle = new LookUpEdit();
            layoutActualJobTitle = new LayoutControlItem();
            txbEmail = new TextEdit();
            layoutEmail = new LayoutControlItem();
            txbPhone = new TextEdit();
            layoutPhone = new LayoutControlItem();
            dateHire = new DateEdit();
            layoutHire = new LayoutControlItem();
            dateJobEffective = new DateEdit();
            layoutJobEffective = new LayoutControlItem();
            datePlannedResign = new DateEdit();
            layoutPlannedResign = new LayoutControlItem();
            dateResign = new DateEdit();
            layoutResign = new LayoutControlItem();
            cbbEmploymentStatus = new ComboBoxEdit();
            layoutEmploymentStatus = new LayoutControlItem();
            chkAccountActive = new CheckEdit();
            layoutAccountActive = new LayoutControlItem();
            dateBirth = new DateEdit();
            layoutBirth = new LayoutControlItem();
            cbbGender = new ComboBoxEdit();
            layoutGender = new LayoutControlItem();
            txbCitizenId = new TextEdit();
            layoutCitizenId = new LayoutControlItem();
            txbNationality = new TextEdit();
            layoutNationality = new LayoutControlItem();
            txbPersonalPhone = new TextEdit();
            layoutPersonalPhone = new LayoutControlItem();
            txbFamilyPhone = new TextEdit();
            layoutFamilyPhone = new LayoutControlItem();
            txbHomeAddress = new TextEdit();
            layoutHomeAddress = new LayoutControlItem();
            cbbEducationLevel = new LookUpEdit();
            layoutEducationLevel = new LayoutControlItem();
            txbSchoolName = new TextEdit();
            layoutSchoolName = new LayoutControlItem();
            txbComputerName = new TextEdit();
            layoutComputerName = new LayoutControlItem();
            txbIpAddress = new TextEdit();
            layoutIpAddress = new LayoutControlItem();

            ((ISupportInitialize)barManager).BeginInit();
            ((ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            SuspendLayout();

            barManager.Bars.Add(barTools);
            barManager.DockControls.Add(barDockControlTop);
            barManager.DockControls.Add(barDockControlBottom);
            barManager.DockControls.Add(barDockControlLeft);
            barManager.DockControls.Add(barDockControlRight);
            barManager.Form = this;
            barManager.Items.AddRange(new BarItem[] { btnSave, btnCancel });
            barManager.MaxItemId = 2;
            barManager.MainMenu = barTools;
            barTools.DockStyle = BarDockStyle.Top;
            barTools.OptionsBar.AllowQuickCustomization = false;
            barTools.OptionsBar.DrawDragBorder = false;
            barTools.OptionsBar.UseWholeRow = true;
            barTools.BarAppearance.Disabled.Font = new Font("Microsoft JhengHei UI", 12F);
            barTools.BarAppearance.Disabled.Options.UseFont = true;
            foreach (var appearance in new[] { barTools.BarAppearance.Normal, barTools.BarAppearance.Hovered, barTools.BarAppearance.Pressed })
            {
                appearance.Font = new Font("Microsoft JhengHei UI", 14.25F);
                appearance.ForeColor = Color.Black;
                appearance.Options.UseFont = true;
                appearance.Options.UseForeColor = true;
            }

            btnSave.Caption = "儲存";
            btnSave.Id = 0;
            btnSave.ImageOptions.SvgImage = SvgIconCatalog.Confirm;
            btnSave.ImageOptions.SvgImageSize = new Size(32, 32);
            btnSave.PaintStyle = BarItemPaintStyle.CaptionGlyph;
            btnSave.ItemClick += btnSave_ItemClick;
            btnCancel.Caption = "取消";
            btnCancel.Id = 1;
            btnCancel.ImageOptions.SvgImage = SvgIconCatalog.Cancel;
            btnCancel.ImageOptions.SvgImageSize = new Size(32, 32);
            btnCancel.PaintStyle = BarItemPaintStyle.CaptionGlyph;
            btnCancel.ItemClick += btnCancel_ItemClick;
            barTools.LinksPersistInfo.AddRange(new[] { new LinkPersistInfo(btnSave), new LinkPersistInfo(btnCancel) });

            barDockControlTop.Dock = DockStyle.Top;
            barDockControlTop.Manager = barManager;
            barDockControlBottom.Dock = DockStyle.Bottom;
            barDockControlBottom.Manager = barManager;
            barDockControlLeft.Dock = DockStyle.Left;
            barDockControlLeft.Manager = barManager;
            barDockControlRight.Dock = DockStyle.Right;
            barDockControlRight.Manager = barManager;

            layoutControl.AllowCustomization = false;
            layoutControl.Dock = DockStyle.Fill;
            layoutControl.Root = Root;
            Root.EnableIndentsWithoutBorders = DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Add(profileTabs);
            profileTabs.AppearanceTabPage.Header.Font = new Font("Microsoft JhengHei UI", 14.25F);
            profileTabs.AppearanceTabPage.Header.Options.UseFont = true;
            profileTabs.TabPages.AddRange(new[] { generalGroup, personalGroup, educationGroup, deviceGroup });
            profileTabs.SelectedTabPage = generalGroup;

            ConfigurePage(generalGroup, "基本資料", 2, 7);
            AddField(generalGroup, layoutUserId, txbUserId, "人員編號<color=red>*</color>", 0, 0);
            AddField(generalGroup, layoutDepartment, cbbDepartment, "部門<color=red>*</color>", 1, 0);
            AddField(generalGroup, layoutDisplayNameTW, txbDisplayNameTW, "中文姓名", 0, 1);
            AddField(generalGroup, layoutDisplayNameVN, txbDisplayNameVN, "越文姓名", 1, 1);
            AddField(generalGroup, layoutJobTitle, cbbJobTitle, "編制職務", 0, 2);
            AddField(generalGroup, layoutActualJobTitle, cbbActualJobTitle, "實際職務", 1, 2);
            AddField(generalGroup, layoutEmail, txbEmail, "公司電子郵件", 0, 3);
            AddField(generalGroup, layoutPhone, txbPhone, "公司電話", 1, 3);
            AddField(generalGroup, layoutHire, dateHire, "到職日期", 0, 4);
            AddField(generalGroup, layoutJobEffective, dateJobEffective, "職務生效日期", 1, 4);
            AddField(generalGroup, layoutPlannedResign, datePlannedResign, "預計離職日期", 0, 5);
            AddField(generalGroup, layoutResign, dateResign, "離職日期", 1, 5);
            AddField(generalGroup, layoutEmploymentStatus, cbbEmploymentStatus, "任職狀態", 0, 6);
            AddField(generalGroup, layoutAccountActive, chkAccountActive, "", 1, 6);

            ConfigurePage(personalGroup, "個人資料", 2, 4);
            AddField(personalGroup, layoutBirth, dateBirth, "出生日期", 0, 0);
            AddField(personalGroup, layoutGender, cbbGender, "性別", 1, 0);
            AddField(personalGroup, layoutCitizenId, txbCitizenId, "身份證號", 0, 1);
            AddField(personalGroup, layoutNationality, txbNationality, "國籍", 1, 1);
            AddField(personalGroup, layoutPersonalPhone, txbPersonalPhone, "個人電話", 0, 2);
            AddField(personalGroup, layoutFamilyPhone, txbFamilyPhone, "家人電話", 1, 2);
            AddField(personalGroup, layoutHomeAddress, txbHomeAddress, "居住地址", 0, 3, 2);

            ConfigurePage(educationGroup, "學歷", 1, 2);
            AddField(educationGroup, layoutEducationLevel, cbbEducationLevel, "認定學歷", 0, 0);
            AddField(educationGroup, layoutSchoolName, txbSchoolName, "學校名稱", 0, 1);

            ConfigurePage(deviceGroup, "電腦資料", 1, 2);
            AddField(deviceGroup, layoutComputerName, txbComputerName, "電腦名稱", 0, 0);
            AddField(deviceGroup, layoutIpAddress, txbIpAddress, "IP 位址", 0, 1);

            txbUserId.Properties.MaxLength = 10;
            txbDisplayNameTW.Properties.MaxLength = 100;
            txbDisplayNameVN.Properties.MaxLength = 200;
            txbEmail.Properties.MaxLength = 200;
            txbPhone.Properties.MaxLength = 30;
            txbCitizenId.Properties.MaxLength = 50;
            txbNationality.Properties.MaxLength = 100;
            txbPersonalPhone.Properties.MaxLength = 30;
            txbFamilyPhone.Properties.MaxLength = 30;
            txbHomeAddress.Properties.MaxLength = 300;
            txbSchoolName.Properties.MaxLength = 200;
            txbComputerName.Properties.MaxLength = 100;
            txbIpAddress.Properties.MaxLength = 45;
            cbbDepartment.Properties.NullText = "請選擇部門";
            foreach (var editor in new[] { cbbJobTitle, cbbActualJobTitle, cbbEducationLevel })
                editor.Properties.AllowNullInput = DefaultBoolean.True;
            cbbJobTitle.Properties.NullText = "請選擇編制職務";
            cbbActualJobTitle.Properties.NullText = "請選擇實際職務";
            cbbActualJobTitle.ToolTip = "網域登入時會依網域資料更新實際職務。";
            cbbEducationLevel.Properties.NullText = "請選擇認定學歷";
            cbbEducationLevel.Properties.Columns.Add(new LookUpColumnInfo("Name", "認定學歷"));
            cbbEmploymentStatus.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cbbEmploymentStatus.Properties.Items.AddRange(new object[] { "停職", "在職", "留職停薪", "離職" });
            cbbGender.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cbbGender.Properties.Items.AddRange(new object[] { "未填寫", "男", "女" });
            chkAccountActive.Text = "啟用登入帳號";

            Controls.Add(layoutControl);
            Controls.Add(barDockControlLeft);
            Controls.Add(barDockControlRight);
            Controls.Add(barDockControlBottom);
            Controls.Add(barDockControlTop);
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(850, 460);
            MinimumSize = new Size(720, 425);
            Font = new Font("Microsoft JhengHei UI", 12F);
            StartPosition = FormStartPosition.CenterParent;
            Text = "人員資料";
            IconOptions.Icon = Properties.Resources.AppIcon;

            ((ISupportInitialize)barManager).EndInit();
            ((ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private static void ConfigurePage(LayoutControlGroup page, string caption, int columns, int rows)
        {
            page.Text = caption;
            page.LayoutMode = LayoutMode.Table;
            for (int column = 0; column < columns; column++)
                page.OptionsTableLayoutGroup.ColumnDefinitions.Add(new ColumnDefinition
                {
                    SizeType = SizeType.Percent,
                    Width = 100D / columns
                });
            for (int row = 0; row < rows; row++)
                page.OptionsTableLayoutGroup.RowDefinitions.Add(new RowDefinition { SizeType = SizeType.AutoSize });
            page.OptionsTableLayoutGroup.RowDefinitions.Add(new RowDefinition { SizeType = SizeType.Percent, Height = 100 });
        }

        private void AddField(LayoutControlGroup page, LayoutControlItem item, BaseEdit editor,
            string caption, int column, int row, int columnSpan = 1)
        {
            layoutControl.Controls.Add(editor);
            editor.TabIndex = row * 2 + column;
            editor.Properties.Appearance.Font = new Font("Microsoft JhengHei UI", 14.25F);
            editor.Properties.Appearance.ForeColor = Color.Black;
            editor.Properties.Appearance.Options.UseFont = true;
            editor.Properties.Appearance.Options.UseForeColor = true;
            if (editor is LookUpEdit lookup)
            {
                lookup.Properties.AppearanceDropDown.Font = editor.Properties.Appearance.Font;
                lookup.Properties.AppearanceDropDown.Options.UseFont = true;
            }
            if (editor is ComboBoxEdit comboBox)
            {
                comboBox.Properties.AppearanceDropDown.Font = editor.Properties.Appearance.Font;
                comboBox.Properties.AppearanceDropDown.Options.UseFont = true;
            }

            item.Control = editor;
            item.Text = caption;
            item.TextVisible = caption.Length != 0;
            item.AllowHtmlStringInCaption = true;
            item.AppearanceItemCaption.Font = editor.Properties.Appearance.Font;
            item.AppearanceItemCaption.ForeColor = Color.Black;
            item.AppearanceItemCaption.Options.UseFont = true;
            item.AppearanceItemCaption.Options.UseForeColor = true;
            item.TextSize = new Size(116, 24);
            item.OptionsTableLayoutItem.ColumnIndex = column;
            item.OptionsTableLayoutItem.RowIndex = row;
            item.OptionsTableLayoutItem.ColumnSpan = columnSpan;
            page.Add(item);
        }
    }
}
