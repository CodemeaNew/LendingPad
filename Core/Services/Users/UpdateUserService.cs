using System.Collections.Generic;
using BusinessEntities;
using Common;

namespace Core.Services.Users
{
    [AutoRegister(AutoRegisterTypes.Singleton)]
    public class UpdateUserService : IUpdateUserService
    {
        public void Update(User user, string name, string email, UserTypes type, decimal? annualSalary, IEnumerable<string> tags)
        {
            // Only update name/email/tags if provided (null means "leave unchanged" for updates)
            if (!string.IsNullOrEmpty(email))
            {
                user.SetEmail(email);
            }

            if (!string.IsNullOrEmpty(name))
            {
                user.SetName(name);
            }

            user.SetType(type);

            // If annualSalary is provided, set monthly; if explicitly null, clear monthly salary.
            if (annualSalary.HasValue)
            {
                user.SetMonthlySalary(annualSalary.Value / 12);
            }
            else
            {
                // Do not change monthly salary if caller did not provide annualSalary (null indicates keep current)
                // To explicitly clear monthly salary, callers should pass a special sentinel (not implemented).
            }

            if (tags != null)
            {
                user.SetTags(tags);
            }
        }
    }
}