using Microsoft.AspNetCore.Identity;
namespace MySite.Web.Models
{
public interface ICustomPasswordValidator<T> where T : class {
 
    Task<IdentityResult> ValidateAsync(UserManager<T> manager, T user, string password);
};

public interface ICustomUserValidator<TUser> where TUser : class {
    Task<IdentityResult> ValidateAsync(UserManager<TUser> manager, TUser user);
};
}