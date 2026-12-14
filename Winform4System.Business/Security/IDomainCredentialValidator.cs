namespace Winform4System.Business.Security
{
    public enum DomainCredentialValidationResult
    {
        Valid,
        Invalid,
        Unavailable
    }

    public interface IDomainCredentialValidator
    {
        DomainCredentialValidationResult Validate(string accountName, string password, bool readEmployeeDetails, out DomainEmployeeDetails employeeDetails);
    }

    public sealed class DomainEmployeeDetails
    {
        public string DisplayName { get; set; }
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
        public string JobTitleName { get; set; }
    }
}
