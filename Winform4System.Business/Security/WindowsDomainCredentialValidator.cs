using System;
using System.DirectoryServices.Protocols;
using System.Net;
using System.Text.RegularExpressions;

namespace Winform4System.Business.Security
{
    public sealed class WindowsDomainCredentialValidator : IDomainCredentialValidator
    {
        public const string DomainName = "vn.fpg.com";
        private static readonly Regex DisplayNamePattern = new Regex(@"\ALG(?<code>[0-9]{4})\s*/\s*(?<name>.+)\z", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        public DomainCredentialValidationResult Validate(string accountName, string password)
        {
            return Validate(accountName, password, false, out _);
        }

        public DomainCredentialValidationResult Validate(string accountName, string password, bool readEmployeeDetails, out DomainEmployeeDetails employeeDetails)
        {
            employeeDetails = null;
            if (string.IsNullOrWhiteSpace(accountName) || string.IsNullOrEmpty(password))
                return DomainCredentialValidationResult.Invalid;

            try
            {
                string userName = NormalizeUserName(accountName);
                var credentials = new NetworkCredential(userName, password, DomainName);
                using (var connection = new LdapConnection(
                    new LdapDirectoryIdentifier(DomainName), credentials, AuthType.Negotiate))
                {
                    connection.Timeout = TimeSpan.FromSeconds(10);
                    connection.SessionOptions.ProtocolVersion = 3;
                    connection.SessionOptions.Signing = true;
                    connection.SessionOptions.Sealing = true;
                    // Dùng tài khoản được nhập, không phụ thuộc tài khoản Windows hoặc trạng thái join domain.
                    connection.Bind();
                    if (readEmployeeDetails)
                        employeeDetails = ReadEmployeeDetails(connection, userName);
                    return DomainCredentialValidationResult.Valid;
                }
            }
            catch (LdapException exception)
            {
                return ClassifyLdapFailure(exception.ErrorCode);
            }
        }

        private static DomainEmployeeDetails ReadEmployeeDetails(LdapConnection connection, string userName)
        {
            if (!Regex.IsMatch(userName, @"\AVNW[0-9]{7}\z"))
                return null;

            try
            {
                var request = new SearchRequest(
                    "DC=vn,DC=fpg,DC=com",
                    "(&(objectCategory=person)(objectClass=user)(sAMAccountName=" + userName + "))",
                    SearchScope.Subtree,
                    "displayName", "description", "departmentNumber", "department", "title");
                var response = (SearchResponse)connection.SendRequest(request, TimeSpan.FromSeconds(5));
                if (response.Entries.Count != 1)
                    return null;

                var attributes = response.Entries[0].Attributes;
                return ParseEmployeeDetails(
                    ReadSingleValue(attributes["displayName"]),
                    ReadSingleValue(attributes["description"]),
                    ReadSingleValue(attributes["departmentNumber"]),
                    ReadSingleValue(attributes["department"]),
                    ReadSingleValue(attributes["title"]));
            }
            catch (DirectoryOperationException)
            {
                return null;
            }
            catch (LdapException)
            {
                return null;
            }
        }

        internal static DomainEmployeeDetails ParseEmployeeDetails(string displayName, string description,
            string departmentCode, string departmentName, string jobTitleName)
        {
            Match displayNameMatch = DisplayNamePattern.Match(displayName ?? string.Empty);
            Match departmentMatch = displayNameMatch.Success
                ? displayNameMatch
                : DisplayNamePattern.Match(description ?? string.Empty);
            return new DomainEmployeeDetails
            {
                DisplayName = displayNameMatch.Success ? displayNameMatch.Groups["name"].Value.Trim()
                    : displayName ?? (departmentMatch.Success ? departmentMatch.Groups["name"].Value.Trim() : null),
                DepartmentCode = departmentCode ?? (departmentMatch.Success ? departmentMatch.Groups["code"].Value : null),
                DepartmentName = departmentName,
                JobTitleName = jobTitleName
            };
        }

        private static string ReadSingleValue(DirectoryAttribute attribute)
        {
            return attribute != null && attribute.Count == 1 ? (attribute[0] as string)?.Trim() : null;
        }

        internal static DomainCredentialValidationResult ClassifyLdapFailure(int errorCode)
        {
            // Chỉ lỗi kết nối/timeout mới cho phép tầng đăng nhập thử mật khẩu cache.
            switch (errorCode)
            {
                case 51: // LDAP_BUSY
                case 52: // LDAP_UNAVAILABLE
                case 81: // LDAP_SERVER_DOWN
                case 85: // LDAP_TIMEOUT
                case 91: // LDAP_CONNECT_ERROR
                    return DomainCredentialValidationResult.Unavailable;
                default:
                    return DomainCredentialValidationResult.Invalid;
            }
        }

        private static string NormalizeUserName(string accountName)
        {
            string normalized = accountName.Trim();
            int slashIndex = normalized.LastIndexOf('\\');
            if (slashIndex >= 0 && slashIndex < normalized.Length - 1)
                normalized = normalized.Substring(slashIndex + 1);

            int atIndex = normalized.IndexOf('@');
            return atIndex > 0 ? normalized.Substring(0, atIndex) : normalized;
        }
    }
}
