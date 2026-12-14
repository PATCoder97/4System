using System;
using System.Text.RegularExpressions;
using Winform4System.Business.Security;
using Winform4System.Core.Models;
using Winform4System.DataAccess.Models;
using Winform4System.DataAccess.Repositories;

namespace Winform4System.Business.Services
{
    public sealed class AuthenticationService : IAuthenticationService
    {
        private static readonly Regex UserIdPattern = new Regex(@"\AVNW[0-9]{7}\z", RegexOptions.CultureInvariant);

        private readonly IUserAccountRepository _repository;
        private readonly IDomainCredentialValidator _domainCredentialValidator;
        private readonly PasswordHasher _passwordHasher;
        private readonly AuthenticationPolicyService _policyService;

        public AuthenticationService(IUserAccountRepository repository, IDomainCredentialValidator domainCredentialValidator, PasswordHasher passwordHasher, AuthenticationPolicyService policyService)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _domainCredentialValidator = domainCredentialValidator ?? throw new ArgumentNullException(nameof(domainCredentialValidator));
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
            _policyService = policyService ?? throw new ArgumentNullException(nameof(policyService));
        }

        public AuthenticationResult Authenticate(string userId, string password)
        {
            string normalizedUserId = (userId ?? string.Empty).Trim().ToUpperInvariant();
            if (normalizedUserId.Length == 0 || string.IsNullOrEmpty(password))
                return AuthenticationResult.Failure(AuthenticationFailureReason.MissingCredentials);

            bool isEmployeeCode = UserIdPattern.IsMatch(normalizedUserId);
            UserAccountRecord account = isEmployeeCode
                ? _repository.FindByUserId(normalizedUserId)
                : null;
            if (account != null && account.LockoutEndUtc.HasValue && account.LockoutEndUtc.Value > DateTime.UtcNow)
                return AuthenticationResult.Failure(AuthenticationFailureReason.LockedOut);

            bool needsProfile = isEmployeeCode && (account == null || (account.IsActive && !account.HasEmployeeProfile));
            bool readEmployeeDetails = isEmployeeCode && (account == null || account.IsActive);
            DomainCredentialValidationResult domainResult = _domainCredentialValidator.Validate(
                normalizedUserId, password, readEmployeeDetails, out DomainEmployeeDetails employeeDetails);
            bool validatedByDomain = domainResult == DomainCredentialValidationResult.Valid;
            if (needsProfile && validatedByDomain && (account == null || employeeDetails != null))
                account = _repository.ProvisionDomainAccount(normalizedUserId, employeeDetails?.DisplayName,
                    employeeDetails?.DepartmentCode, employeeDetails?.DepartmentName);
            bool validatedByCache = domainResult == DomainCredentialValidationResult.Unavailable
                && account != null
                && account.IsActive
                && _passwordHasher.Verify(password, account.CachedDomainPasswordHash);
            if (domainResult == DomainCredentialValidationResult.Unavailable && !validatedByCache)
            {
                if (account == null || string.IsNullOrWhiteSpace(account.CachedDomainPasswordHash))
                    return AuthenticationResult.Failure(AuthenticationFailureReason.DomainUnavailable);
            }

            bool valid = account != null && account.IsActive && (validatedByDomain || validatedByCache);

            if (!valid)
            {
                AuthenticationPolicy policy = _policyService.GetForAuthentication();
                DateTime? lockoutEnd = _repository.RecordFailedLogin(
                    normalizedUserId,
                    policy.MaximumFailedAttempts,
                    policy.LockoutMinutes);

                return AuthenticationResult.Failure(
                    lockoutEnd.HasValue ? AuthenticationFailureReason.LockedOut : AuthenticationFailureReason.InvalidCredentials);
            }

            if (validatedByDomain)
                _repository.UpdateDomainCredentialCache(account.UserId, _passwordHasher.Hash(password));

            if (!_repository.RecordSuccessfulLogin(account.UserId, validatedByDomain ? employeeDetails?.JobTitleName : null))
                return AuthenticationResult.Failure(AuthenticationFailureReason.LockedOut);

            return AuthenticationResult.Success(new UserSession
            {
                SecurityStamp = account.SecurityStamp,
                UserId = account.UserId,
                DisplayNameTW = account.DisplayNameTW,
                DisplayNameVN = account.DisplayNameVN,
                Department = string.IsNullOrWhiteSpace(account.Department) ? "未設定部門" : account.Department,
                DepartmentCode = account.DepartmentCode,
                Role = string.IsNullOrWhiteSpace(account.Roles) ? "一般使用者" : account.Roles,
                PermissionCodes = account.PermissionCodes ?? new string[0]
            });
        }
    }
}
