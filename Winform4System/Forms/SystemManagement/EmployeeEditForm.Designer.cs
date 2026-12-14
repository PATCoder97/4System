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
using LayoutPadding = DevExpress.XtraLayout.Utils.Padding;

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
        private LayoutControlGroup Root, generalGroup, personalGroup;
        private LayoutControlGroup identitySection, employmentSection, personalSection, educationSection, deviceSection;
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
            identitySection = new LayoutControlGroup();
            employmentSection = new LayoutControlGroup();
            personalSection = new LayoutControlGroup();
            educationSection = new LayoutControlGroup();
            deviceSection = new LayoutControlGroup();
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
            Root.Padding = new LayoutPadding(6, 6, 6, 6);
            Root.Add(profileTabs);
            profileTabs.AppearanceTabPage.Header.Font = new Font("Microsoft JhengHei UI", 14.25F);
            profileTabs.AppearanceTabPage.Header.Options.UseFont = true;
            profileTabs.TabPages.AddRange(new[] { generalGroup, personalGroup });
            profileTabs.SelectedTabPage = generalGroup;
            profileTabs.SelectedPageChanged += profileTabs_SelectedPageChanged;

            generalGroup.Text = "工作資料";
            generalGroup.Padding = new LayoutPadding(4, 4, 4, 4);
            ConfigureTable(generalGroup, 1, 2, fillRemainingHeight: true);
            ConfigureSection(generalGroup, identitySection, "基本與聯絡資料", 2, 3, 0, 0);
            AddField(identitySection, layoutUserId, txbUserId, "人員編號<color=red>*</color>", 0, 0);
            AddField(identitySection, layoutDepartment, cbbDepartment, "部門<color=red>*</color>", 1, 0);
            AddField(identitySection, layoutDisplayNameTW, txbDisplayNameTW, "中文姓名", 0, 1);
            AddField(identitySection, layoutDisplayNameVN, txbDisplayNameVN, "越文姓名", 1, 1);
            AddField(identitySection, layoutEmail, txbEmail, "公司電子郵件", 0, 2);
            AddField(identitySection, layoutPhone, txbPhone, "公司電話", 1, 2);

            ConfigureSection(generalGroup, employmentSection, "職務與任職狀態", 2, 4, 0, 1);
            AddField(employmentSection, layoutJobTitle, cbbJobTitle, "編制職務", 0, 0);
            AddField(employmentSection, layoutActualJobTitle, cbbActualJobTitle, "實際職務", 1, 0);
            AddField(employmentSection, layoutHire, dateHire, "到職日期", 0, 1);
            AddField(employmentSection, layoutJobEffective, dateJobEffective, "職務生效日期", 1, 1);
            AddField(employmentSection, layoutPlannedResign, datePlannedResign, "預計離職日期", 0, 2);
            AddField(employmentSection, layoutResign, dateResign, "離職日期", 1, 2);
            AddField(employmentSection, layoutEmploymentStatus, cbbEmploymentStatus, "任職狀態", 0, 3);
            AddField(employmentSection, layoutAccountActive, chkAccountActive, "", 1, 3);

            personalGroup.Text = "個人與補充資料";
            personalGroup.Padding = new LayoutPadding(4, 4, 4, 4);
            ConfigureTable(personalGroup, 2, 2, fillRemainingHeight: true);
            ConfigureSection(personalGroup, personalSection, "個人與聯絡資料", 2, 4, 0, 0);
            personalSection.OptionsTableLayoutItem.ColumnSpan = 2;
            AddField(personalSection, layoutBirth, dateBirth, "出生日期", 0, 0);
            AddField(personalSection, layoutGender, cbbGender, "性別", 1, 0);
            AddField(personalSection, layoutCitizenId, txbCitizenId, "身分證號", 0, 1);
            AddField(personalSection, layoutNationality, txbNationality, "國籍", 1, 1);
            AddField(personalSection, layoutPersonalPhone, txbPersonalPhone, "個人電話", 0, 2);
            AddField(personalSection, layoutFamilyPhone, txbFamilyPhone, "家人電話", 1, 2);
            AddField(personalSection, layoutHomeAddress, txbHomeAddress, "居住地址", 0, 3, 2);

            ConfigureSection(personalGroup, educationSection, "學歷", 1, 2, 0, 1);
            AddField(educationSection, layoutEducationLevel, cbbEducationLevel, "認定學歷", 0, 0);
            AddField(educationSection, layoutSchoolName, txbSchoolName, "學校名稱", 0, 1);

            ConfigureSection(personalGroup, deviceSection, "電腦資料", 1, 2, 1, 1);
            AddField(deviceSection, layoutComputerName, txbComputerName, "電腦名稱", 0, 0);
            AddField(deviceSection, layoutIpAddress, txbIpAddress, "IP 位址", 0, 1);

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
            ClientSize = new Size(880, 486);
            MinimumSize = new Size(810, 380);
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

        private void ConfigureSection(LayoutControlGroup page, LayoutControlGroup section, string caption,
            int columns, int rows, int column, int row)
        {
            section.GroupBordersVisible = false;
            section.EnableIndentsWithoutBorders = DefaultBoolean.True;
            section.TextVisible = false;
            section.OptionsTableLayoutItem.ColumnIndex = column;
            section.OptionsTableLayoutItem.RowIndex = row;
            section.Padding = new LayoutPadding(4, 4, 2, 2);
            section.Spacing = new LayoutPadding(3, 3, 2, 2);
            ConfigureTable(section, columns, rows + 1);
            page.Add(section);

            var separator = new SeparatorControl
            {
                LineOrientation = Orientation.Horizontal,
                LineThickness = 1,
                LineColor = SystemColors.ControlDark,
                Padding = System.Windows.Forms.Padding.Empty,
                TabStop = false
            };
            layoutControl.Controls.Add(separator);

            var heading = new LayoutControlItem
            {
                Control = separator,
                Text = caption,
                TextAlignMode = TextAlignModeItem.AutoSize,
                TextToControlDistance = 10,
                Padding = new LayoutPadding(4, 4, 3, 3)
            };
            heading.AppearanceItemCaption.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            heading.AppearanceItemCaption.Options.UseFont = true;
            heading.OptionsTableLayoutItem.ColumnSpan = columns;
            section.Add(heading);
        }

        private static void ConfigureTable(LayoutControlGroup group, int columns, int rows, bool fillRemainingHeight = false)
        {
            group.LayoutMode = LayoutMode.Table;
            var table = group.OptionsTableLayoutGroup;
            table.ColumnDefinitions.Clear();
            table.RowDefinitions.Clear();
            for (int column = 0; column < columns; column++)
                table.ColumnDefinitions.Add(new ColumnDefinition
                {
                    SizeType = SizeType.Percent,
                    Width = 100D / columns
                });
            for (int row = 0; row < rows; row++)
                table.RowDefinitions.Add(new RowDefinition { SizeType = SizeType.AutoSize });
            if (fillRemainingHeight)
                table.RowDefinitions.Add(new RowDefinition { SizeType = SizeType.Percent, Height = 100 });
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
            item.TextSize = new Size(108, 24);
            item.Padding = new LayoutPadding(4, 4, 1, 1);
            item.OptionsTableLayoutItem.ColumnIndex = column;
            item.OptionsTableLayoutItem.RowIndex = row + 1;
            item.OptionsTableLayoutItem.ColumnSpan = columnSpan;
            page.Add(item);
        }
    }
}
