using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text.RegularExpressions;
using Npgsql;
using Winform4System.DataAccess.Configuration;
using Winform4System.DataAccess.Entities;
using Winform4System.DataAccess.Models;

namespace Winform4System.DataAccess.Repositories
{
    public sealed class EfUserAccountRepository : IUserAccountRepository
    {
        private readonly string _connectionString;

        public EfUserAccountRepository(ConnectionStringProvider connectionStringProvider)
        {
            if (connectionStringProvider == null)
                throw new ArgumentNullException(nameof(connectionStringProvider));

            _connectionString = connectionStringProvider.Get();
        }

        public EfUserAccountRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.", nameof(connectionString));

            _connectionString = connectionString;
        }

        public UserAccountRecord FindByUserId(string userId)
        {
            using (var context = CreateContext())
            {
                var accountData =
                    (from user in context.UserAccounts.AsNoTracking()
                     where user.UserId == userId
                     join employee in context.EmployeeProfiles.AsNoTracking()
                         on user.EmployeeProfileId equals employee.EmployeeProfileId into employees
                     from employee in employees.DefaultIfEmpty()
                     join department in context.Departments.AsNoTracking()
                         on employee.DepartmentId equals department.DepartmentId into departments
                     from department in departments.DefaultIfEmpty()
                     select new
                     {
                         user.UserId,
                         user.CachedDomainPasswordHash,
                         user.LastDomainValidatedAt,
                         user.SecurityStamp,
                         user.IsActive,
                         user.EmployeeProfileId,
                         user.LockoutEndUtc,
                         DisplayNameTW = employee == null ? null : employee.DisplayNameTW,
                         DisplayNameVN = employee == null ? null : employee.DisplayNameVN,
                         DepartmentName = department == null ? null : department.DepartmentName,
                         DepartmentCode = department == null ? null : department.DepartmentCode
                     })
                    .SingleOrDefault();

                if (accountData == null)
                    return null;

                DateTime utcNow = DateTime.UtcNow;
                string[] roleNames =
                    (from userGroup in context.UserGroups.AsNoTracking()
                     join securityGroup in context.SecurityGroups.AsNoTracking()
                         on userGroup.GroupId equals securityGroup.GroupId
                     join groupRole in context.GroupRoles.AsNoTracking()
                         on securityGroup.GroupId equals groupRole.GroupId
                     join role in context.Roles.AsNoTracking()
                         on groupRole.RoleId equals role.RoleId
                     where userGroup.UserId == accountData.UserId
                           && userGroup.IsActive
                           && securityGroup.IsActive
                           && groupRole.IsActive
                           && role.IsActive
                           && (!userGroup.ExpiresAt.HasValue || userGroup.ExpiresAt > utcNow)
                     select role.RoleName)
                    .Distinct()
                    .ToArray();

                string[] permissionCodes =
                    (from userGroup in context.UserGroups.AsNoTracking()
                     join securityGroup in context.SecurityGroups.AsNoTracking()
                         on userGroup.GroupId equals securityGroup.GroupId
                     join groupRole in context.GroupRoles.AsNoTracking()
                         on securityGroup.GroupId equals groupRole.GroupId
                     join role in context.Roles.AsNoTracking()
                         on groupRole.RoleId equals role.RoleId
                     join rolePermission in context.RolePermissions.AsNoTracking()
                         on role.RoleId equals rolePermission.RoleId
                     join permission in context.Permissions.AsNoTracking()
                         on rolePermission.PermissionId equals permission.PermissionId
                     where userGroup.UserId == accountData.UserId
                           && userGroup.IsActive
                           && securityGroup.IsActive
                           && groupRole.IsActive
                           && role.IsActive
                           && rolePermission.IsActive
                           && permission.IsActive
                           && (!userGroup.ExpiresAt.HasValue || userGroup.ExpiresAt > utcNow)
                     select permission.PermissionCode)
                    .Distinct()
                    .ToArray();

                return new UserAccountRecord
                {
                    UserId = accountData.UserId,
                    CachedDomainPasswordHash = accountData.CachedDomainPasswordHash,
                    LastDomainValidatedAt = accountData.LastDomainValidatedAt,
                    SecurityStamp = accountData.SecurityStamp,
                    IsActive = accountData.IsActive,
                    HasEmployeeProfile = accountData.EmployeeProfileId.HasValue,
                    LockoutEndUtc = accountData.LockoutEndUtc.HasValue
                        ? DateTime.SpecifyKind(accountData.LockoutEndUtc.Value, DateTimeKind.Utc)
                        : (DateTime?)null,
                    DisplayNameTW = accountData.DisplayNameTW,
                    DisplayNameVN = accountData.DisplayNameVN,
                    Department = accountData.DepartmentName ?? string.Empty,
                    DepartmentCode = accountData.DepartmentCode ?? string.Empty,
                    Roles = string.Join("、", roleNames),
                    PermissionCodes = permissionCodes
                };
            }
        }

        public UserAccountRecord ProvisionDomainAccount(string userId, string displayName, string departmentCode,
            string departmentName)
        {
            for (int attempt = 0; ; attempt++)
            {
                try
                {
                    using (var context = CreateContext())
                    using (var transaction = context.Database.BeginTransaction())
                    {
                        var account = context.UserAccounts.SingleOrDefault(item => item.UserId == userId);
                        DateTime utcNow = DateTime.UtcNow;
                        if (account == null || (account.IsActive && !account.EmployeeProfileId.HasValue
                            && (!account.LockoutEndUtc.HasValue || account.LockoutEndUtc.Value <= utcNow)))
                        {
                            var employee = context.EmployeeProfiles.SingleOrDefault(profile => profile.EmployeeCode == userId);
                            if (employee != null && (employee.EmploymentStatus != 1
                                || context.UserAccounts.Any(item => item.EmployeeProfileId == employee.EmployeeProfileId)))
                                return account == null ? null : FindByUserId(userId);

                            if (employee == null)
                            {
                                employee = CreateDomainEmployee(context, userId, displayName, departmentCode,
                                    departmentName, utcNow);
                            }

                            if (account == null)
                            {
                                account = new UserAccount { UserId = userId, IsActive = true,
                                    SecurityStamp = Guid.NewGuid(), CreatedAt = utcNow };
                                context.UserAccounts.Add(account);
                                context.AuditLogs.Add(CreateAuditLog(userId, userId, "AUTH.ACCOUNT.PROVISIONED",
                                    "已於首次網域登入時建立帳號。"));
                            }
                            if (employee != null)
                            {
                                account.EmployeeProfileId = employee.EmployeeProfileId;
                                account.UpdatedAt = utcNow;
                                context.AuditLogs.Add(CreateAuditLog(userId, userId, "AUTH.EMPLOYEE.LINKED",
                                    "已於網域登入時連結人員資料。"));
                            }
                            context.SaveChanges();
                        }
                        transaction.Commit();
                    }
                    return FindByUserId(userId);
                }
                catch (DbUpdateException ex) when (attempt < 3
                    && (ex is DbUpdateConcurrencyException
                        || (ex.GetBaseException() is PostgresException postgres
                            && postgres.SqlState == PostgresErrorCodes.UniqueViolation)))
                {
                    // Re-read if another login or an administrator saved the same account or profile.
                }
            }
        }

        private static EmployeeProfile CreateDomainEmployee(Winform4SystemDbContext context, string userId,
            string displayName, string departmentCode, string departmentName, DateTime utcNow)
        {
            if (string.IsNullOrWhiteSpace(displayName))
                return null;

            bool isChineseName = Regex.IsMatch(displayName, @"[\u3400-\u9FFF]");
            if (displayName.Length > (isChineseName ? 100 : 200))
                return null;

            string code = departmentCode?.Trim().ToUpperInvariant() ?? string.Empty;
            if (!Regex.IsMatch(code, @"\A[A-Z0-9._-]{1,30}\z"))
                return null;

            var department = context.Departments.SingleOrDefault(item => item.DepartmentCode == code);
            if (department == null)
            {
                if (string.IsNullOrWhiteSpace(departmentName) || departmentName.Length > 200)
                    return null;

                department = new Department { DepartmentCode = code, DepartmentName = departmentName,
                    IsActive = true, UpdatedAt = utcNow };
                context.Departments.Add(department);
            }
            else if (!department.IsActive)
                return null;

            if (department.DepartmentId == 0)
                context.SaveChanges();
            var employee = new EmployeeProfile
            {
                EmployeeCode = userId,
                DisplayNameTW = isChineseName ? displayName : null,
                DisplayNameVN = isChineseName ? string.Empty : displayName,
                DepartmentId = department.DepartmentId,
                EmploymentStatus = 1,
                UpdatedAt = utcNow
            };
            context.EmployeeProfiles.Add(employee);
            context.SaveChanges();
            return employee;
        }

        private static JobTitle FindOrCreateDomainJobTitle(Winform4SystemDbContext context, string name, DateTime utcNow)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 200)
                return null;

            var existing = context.JobTitles.Where(item => item.JobTitleName == name)
                .OrderByDescending(item => item.IsActive).ThenBy(item => item.JobTitleId).FirstOrDefault();
            if (existing != null)
                return existing;

            const string digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var usedCodes = new HashSet<string>(context.JobTitles.Where(item => item.JobTitleCode.StartsWith("AD"))
                .Select(item => item.JobTitleCode), StringComparer.OrdinalIgnoreCase);
            string code = Enumerable.Range(1, digits.Length * digits.Length - 1)
                .Select(index => "AD" + digits[index / digits.Length] + digits[index % digits.Length])
                .FirstOrDefault(candidate => !usedCodes.Contains(candidate));
            var jobTitle = new JobTitle { JobTitleCode = code ?? "AD" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant(),
                JobTitleName = name, IsActive = true, UpdatedAt = utcNow };
            context.JobTitles.Add(jobTitle);
            return jobTitle;
        }

        public DateTime? RecordFailedLogin(string userId, int maximumAttempts, int lockoutMinutes)
        {
            using (var context = CreateContext())
            using (var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                UserAccount account = context.UserAccounts.SingleOrDefault(item => item.UserId == userId);

                DateTime? lockoutEndUtc = null;
                if (account != null)
                {
                    account.FailedLoginCount++;
                    if (account.FailedLoginCount >= maximumAttempts)
                    {
                        lockoutEndUtc = DateTime.UtcNow.AddMinutes(lockoutMinutes);
                        account.LockoutEndUtc = lockoutEndUtc;
                    }

                    account.UpdatedAt = DateTime.UtcNow;
                }

                context.AuditLogs.Add(CreateAuditLog(
                    account?.UserId,
                    userId,
                    "AUTH.LOGIN.FAILED",
                    "登入失敗。"));
                if (lockoutEndUtc.HasValue)
                {
                    context.AuditLogs.Add(CreateAuditLog(
                        account.UserId,
                        userId,
                        "AUTH.ACCOUNT.LOCKED",
                        "登入失敗次數過多，帳號已暫時鎖定。"));
                }
                context.SaveChanges();
                transaction.Commit();
                return lockoutEndUtc;
            }
        }

        public void UpdateDomainCredentialCache(string userId, string passwordHash)
        {
            using (var context = CreateContext())
            using (var transaction = context.Database.BeginTransaction())
            {
                UserAccount account = context.UserAccounts.SingleOrDefault(item => item.UserId == userId);
                if (account == null || !account.IsActive) return;
                account.CachedDomainPasswordHash = passwordHash;
                account.LastDomainValidatedAt = DateTime.UtcNow;
                account.UpdatedAt = DateTime.UtcNow;
                context.AuditLogs.Add(CreateAuditLog(account.UserId, account.UserId, "AUTH.DOMAIN.CACHE.REFRESHED", "已更新離線登入驗證資料。"));
                context.SaveChanges();
                transaction.Commit();
            }
        }

        public bool RecordSuccessfulLogin(string userId, string actualJobTitleName)
        {
            for (int attempt = 0; ; attempt++)
            {
                try
                {
                    return SaveSuccessfulLogin(userId, actualJobTitleName);
                }
                catch (Exception ex) when (attempt < 3 && (ex is DbUpdateConcurrencyException
                    || (ex.GetBaseException() is PostgresException postgres
                        && (postgres.SqlState == PostgresErrorCodes.UniqueViolation
                            || postgres.SqlState == PostgresErrorCodes.SerializationFailure))))
                {
                    // Another login or an administrator may have updated the profile or job title.
                }
            }
        }

        private bool SaveSuccessfulLogin(string userId, string actualJobTitleName)
        {
            using (var context = CreateContext())
            using (var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                UserAccount account = context.UserAccounts.SingleOrDefault(item => item.UserId == userId);
                DateTime utcNow = DateTime.UtcNow;
                if (account == null
                    || !account.IsActive
                    || (account.LockoutEndUtc.HasValue && account.LockoutEndUtc.Value > utcNow))
                {
                    return false;
                }

                SyncActualJobTitle(context, account, actualJobTitleName, utcNow);
                bool wasAutomaticallyUnlocked = account.LockoutEndUtc.HasValue;
                account.FailedLoginCount = 0;
                account.LockoutEndUtc = null;
                account.LastLoginAt = utcNow;
                account.UpdatedAt = utcNow;
                context.AuditLogs.Add(CreateAuditLog(
                    account.UserId,
                    userId,
                    "AUTH.LOGIN.SUCCEEDED",
                    "登入成功。"));
                if (wasAutomaticallyUnlocked)
                {
                    context.AuditLogs.Add(CreateAuditLog(
                        account.UserId,
                        userId,
                        "AUTH.ACCOUNT.UNLOCKED",
                        "鎖定期間已結束，帳號已自動解除鎖定。"));
                }
                context.SaveChanges();
                transaction.Commit();
                return true;
            }
        }

        private static void SyncActualJobTitle(Winform4SystemDbContext context, UserAccount account, string title, DateTime utcNow)
        {
            if (!account.EmployeeProfileId.HasValue || string.IsNullOrWhiteSpace(title))
                return;

            var employee = context.EmployeeProfiles.Find(account.EmployeeProfileId.Value);
            if (employee == null)
                return;

            var jobTitle = FindOrCreateDomainJobTitle(context, title.Trim(), utcNow);
            if (jobTitle == null || !jobTitle.IsActive)
                return;
            if (jobTitle.JobTitleId == 0)
                context.SaveChanges();
            if (employee.ActualJobTitleId == jobTitle.JobTitleId)
                return;

            employee.ActualJobTitleId = jobTitle.JobTitleId;
            employee.UpdatedAt = utcNow;
            AuditLog audit = CreateAuditLog(account.UserId, account.UserId, "AUTH.EMPLOYEE.ACTUAL_JOB_TITLE.SYNC",
                "已依網域資料更新實際職務。");
            audit.EntityName = "hr_EmployeeProfile";
            audit.EntityId = account.UserId;
            context.AuditLogs.Add(audit);
        }

        private Winform4SystemDbContext CreateContext()
        {
            return new Winform4SystemDbContext(_connectionString);
        }

        private static AuditLog CreateAuditLog(string userId, string attemptedUserId, string actionCode, string description)
        {
            return new AuditLog
            {
                UserId = userId,
                AttemptedUserId = attemptedUserId,
                ActionCode = actionCode,
                Description = description,
                MachineName = Environment.MachineName
            };
        }
    }
}
