using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Winform4System.Business.Services;

namespace Winform4System.Forms.SystemManagement
{
    public sealed partial class EmployeeEditForm : XtraForm
    {
        private readonly EmployeeListItem _source;
        public EmployeeEditModel Value { get; private set; }

        public EmployeeEditForm(EmployeeListItem source, EmployeeDetailsModel details,
            IEnumerable<DepartmentOption> departments, IEnumerable<JobTitleOption> jobTitles,
            IEnumerable<EducationLevelOption> educationLevels)
        {
            _source = source;
            InitializeComponent();
            Load += (sender, args) => Winform4System.Helpers.DialogLayoutHelper.FitToWorkingArea(this);
            BindLookup(cbbDepartment, departments, nameof(DepartmentOption.DisplayName), nameof(DepartmentOption.DepartmentId));
            var availableJobTitles = jobTitles.ToList();
            BindLookup(cbbJobTitle, availableJobTitles, nameof(JobTitleOption.DisplayName), nameof(JobTitleOption.JobTitleId));
            BindLookup(cbbActualJobTitle, availableJobTitles, nameof(JobTitleOption.DisplayName), nameof(JobTitleOption.JobTitleId));
            BindLookup(cbbEducationLevel, educationLevels, nameof(EducationLevelOption.Name), nameof(EducationLevelOption.Code));
            LoadValues(details);
        }

        private static void BindLookup<T>(LookUpEdit editor, IEnumerable<T> values, string displayMember, string valueMember)
        {
            editor.Properties.DataSource = values.ToList();
            editor.Properties.DisplayMember = displayMember;
            editor.Properties.ValueMember = valueMember;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            FitHeightToSelectedTab();
        }

        private void profileTabs_SelectedPageChanged(object sender, EventArgs e)
        {
            if (Visible && IsHandleCreated)
                BeginInvoke((Action)FitHeightToSelectedTab);
        }

        private void FitHeightToSelectedTab()
        {
            if (IsDisposed || !Visible || WindowState != FormWindowState.Normal) return;

            int contentBottom = profileTabs.SelectedTabPage == generalGroup
                ? Math.Max(cbbEmploymentStatus.Bottom, chkAccountActive.Bottom)
                : Math.Max(txbSchoolName.Bottom, txbIpAddress.Bottom);
            int bottomMargin = (int)Math.Round(22 * DeviceDpi / 96f);
            int requiredHeight = Height + contentBottom + bottomMargin - layoutControl.ClientSize.Height;
            MinimumSize = new Size(MinimumSize.Width, requiredHeight);
            Height = requiredHeight;
            Winform4System.Helpers.DialogLayoutHelper.FitToWorkingArea(this);
            layoutControl.AutoScroll = Height < requiredHeight;
            Top = Math.Min(Top, Screen.FromControl(this).WorkingArea.Bottom - Height);
        }

        private void LoadValues(EmployeeDetailsModel details)
        {
            dateBirth.EditValue = details.BirthDate;
            cbbGender.SelectedIndex = details.Gender == "M" ? 1 : details.Gender == "F" ? 2 : 0;
            txbCitizenId.Text = details.CitizenId;
            txbNationality.Text = details.Nationality;
            txbHomeAddress.Text = details.HomeAddress;
            txbPersonalPhone.Text = details.PersonalPhone;
            txbFamilyPhone.Text = details.FamilyPhone;
            cbbEducationLevel.EditValue = details.EducationLevelCode;
            txbSchoolName.Text = details.SchoolName;
            dateJobEffective.EditValue = details.JobEffectiveDate;
            datePlannedResign.EditValue = details.PlannedResignDate;
            dateResign.EditValue = details.ResignDate;
            txbComputerName.Text = details.ComputerName;
            txbIpAddress.Text = details.IpAddress;

            if (_source == null)
            {
                cbbEmploymentStatus.SelectedIndex = 1;
                chkAccountActive.Checked = true;
                Text = "新增人員";
                return;
            }

            txbUserId.Text = _source.UserId;
            txbUserId.ReadOnly = true;
            txbDisplayNameTW.Text = _source.DisplayNameTW;
            txbDisplayNameVN.Text = _source.DisplayNameVN;
            cbbDepartment.EditValue = _source.DepartmentId;
            cbbJobTitle.EditValue = _source.JobTitleId;
            cbbActualJobTitle.EditValue = _source.ActualJobTitleId;
            txbEmail.Text = _source.WorkEmail;
            txbPhone.Text = _source.WorkPhone;
            dateHire.EditValue = _source.HireDate;
            cbbEmploymentStatus.SelectedIndex = _source.EmploymentStatus;
            chkAccountActive.Checked = _source.IsAccountActive;
            Text = "編輯人員";

            if (!_source.EmployeeProfileId.HasValue)
            {
                cbbDepartment.EditValue = null;
                cbbEmploymentStatus.SelectedIndex = 1;
                chkAccountActive.Enabled = false;
                Text = "補建人員資料";
            }
        }

        private void btnCancel_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txbUserId.Text) || cbbDepartment.EditValue == null
                || (string.IsNullOrWhiteSpace(txbDisplayNameVN.Text) && string.IsNullOrWhiteSpace(txbDisplayNameTW.Text)))
            {
                XtraMessageBox.Show("請填寫人員編號、部門及至少一種姓名。", "資料不完整", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Value = new EmployeeEditModel
            {
                EmployeeProfileId = _source?.EmployeeProfileId,
                UserId = txbUserId.Text,
                DisplayNameTW = txbDisplayNameTW.Text,
                DisplayNameVN = txbDisplayNameVN.Text,
                DepartmentId = (int)cbbDepartment.EditValue,
                JobTitleId = cbbJobTitle.EditValue as int?,
                ActualJobTitleId = cbbActualJobTitle.EditValue as int?,
                WorkEmail = txbEmail.Text,
                WorkPhone = txbPhone.Text,
                HireDate = dateHire.EditValue as DateTime?,
                EmploymentStatus = (byte)Math.Max(0, cbbEmploymentStatus.SelectedIndex),
                IsAccountActive = chkAccountActive.Checked,
                EmployeeRowVersion = _source?.EmployeeRowVersion,
                AccountRowVersion = _source?.AccountRowVersion,
                Details = new EmployeeDetailsModel
                {
                    BirthDate = dateBirth.EditValue as DateTime?,
                    Gender = cbbGender.SelectedIndex == 1 ? "M" : cbbGender.SelectedIndex == 2 ? "F" : null,
                    CitizenId = txbCitizenId.Text,
                    Nationality = txbNationality.Text,
                    HomeAddress = txbHomeAddress.Text,
                    PersonalPhone = txbPersonalPhone.Text,
                    FamilyPhone = txbFamilyPhone.Text,
                    EducationLevelCode = cbbEducationLevel.EditValue as string,
                    SchoolName = txbSchoolName.Text,
                    JobEffectiveDate = dateJobEffective.EditValue as DateTime?,
                    PlannedResignDate = datePlannedResign.EditValue as DateTime?,
                    ResignDate = dateResign.EditValue as DateTime?,
                    ComputerName = txbComputerName.Text,
                    IpAddress = txbIpAddress.Text
                }
            };
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
