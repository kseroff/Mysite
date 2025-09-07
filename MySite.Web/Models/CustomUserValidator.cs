using System.Collections.Generic;
using System.Threading.Tasks;
using MySite.Core.Models.Database;
using Microsoft.AspNetCore.Identity;
 
namespace MySite.Web.Models
{
    public class CustomUserValidator : ICustomUserValidator<Users>
    {
        public Task<IdentityResult> ValidateAsync(UserManager<Users> manager, Users user)
        {
            List<IdentityError> errors = new List<IdentityError>();
 
            if (user.UserName.Contains("admin"))
            {
                errors.Add(new IdentityError
                {
                    Description = "Ник пользователя не должен содержать слово 'admin'"
                });
            }
            return Task.FromResult(errors.Count == 0 ?
                IdentityResult.Success : IdentityResult.Failed(errors.ToArray()));
        }
    }
}