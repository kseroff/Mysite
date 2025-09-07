namespace MySite.Core.Services;

using MySite.Core.Models.Database;
using MySite.Core.ViewModel;

public interface IUserManager{
 Task<bool> Login(LoginModel model);
 Task<bool> Register (RegisterModel model);
 Task<bool> DeleteUser(string userName);
 Task<object> GetUserInfo(string userName);
 byte[] GenerateSalt();
 byte[] HashPassword(string password, byte[] salt);
 Task<bool> AddRoleAsync(string roleName);
 Task<bool> RemoveRoleAsync(string roleId);
 Task<bool> EditUserRolesAsync(EditUserRolesModel model);
 Task<IList<string>> GetRolesAsync(string userId);
 Task<IList<string>> GetAllRolesAsync();
 Task<Users> FindByNameAsync(string userName);
 Task<bool> AddToRoleAsync(string userId, string roleName);
 Task<bool> RemoveFromRoleAsync(string userId, string roleName);
}