using System;
using Winform4System.DataAccess.Models;

namespace Winform4System.DataAccess.Repositories
{
    public interface IUserAccountRepository
    {
        UserAccountRecord FindByUserId(string userId);
        UserAccountRecord ProvisionDomainAccount(string userId, string displayName, string departmentCode, string departmentName);
        void UpdateDomainCredentialCache(string userId, string passwordHash);
        DateTime? RecordFailedLogin(string userId, int maximumAttempts, int lockoutMinutes);
        bool RecordSuccessfulLogin(string userId, string actualJobTitleName);
    }
}
