using Microsoft.EntityFrameworkCore; 
using Microsoft.Extensions.Logging; 
using MySite.Core.Models.Database;
using MySite.Core.ViewModel;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace MySite.Core.Services;

public class UsersService: IUserManager
{

private readonly ILogger<UsersService> _logger;
private readonly ApplicationContext _dbContext;
private const int SaltSize = 16;

public UsersService(ILogger<UsersService> logger, ApplicationContext context) { 
    _logger = logger;
    _dbContext = context;
}

public async Task<object> GetUserInfo(string userName)
{
 var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.UserName == userName);
    if (user == null)
        return "Пользователя с таким именем не существует";

    return new
    {
        user.Id,
        user.UserName
    };
}
        public async Task<bool> DeleteUser(string userName)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.UserName == userName);
            if (user == null)
                return false;

            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Login(LoginModel model)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.UserName == model.UserName);
            if (user == null)
                return false;

            // Проверяем хэш пароля
            var hashedPassword = HashPassword(model.Password, user.PasswordSalt);
            return user.PasswordHash.SequenceEqual(hashedPassword);
        }

        public async Task<bool> Register(RegisterModel model)
        {
            if (await _dbContext.Users.AnyAsync(x => x.UserName == model.UserName))
                return false;

            // Генерируем соль и хэшируем пароль
            var salt = GenerateSalt();
            var hashedPassword = HashPassword(model.Password, salt);

            // Создаем нового пользователя
            var newUser = new Users
            {
                Id = Guid.NewGuid().ToString(),
                UserName = model.UserName,
                PasswordHash = hashedPassword,
                PasswordSalt = salt
            };

            // Добавляем пользователя в контекст базы данных и сохраняем изменения
            _dbContext.Users.Add(newUser);
            await AddToRoleAsync(newUser.Id, "employee");
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public byte[] GenerateSalt()
        {
            var salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        public byte[] HashPassword(string password, byte[] salt)
        {
            // Используем KeyDerivation для хэширования пароля
            return KeyDerivation.Pbkdf2(password, salt, KeyDerivationPrf.HMACSHA512, iterationCount: 10000, numBytesRequested: 256 / 8);
        }
        
         public async Task<bool> AddRoleAsync(string roleName)
        {
            if (string.IsNullOrEmpty(roleName))
                return false;

            if (await _dbContext.Roles.AnyAsync(r => r.Name == roleName))
                return false;

            var newRole = new Roles
            {
                Id = Guid.NewGuid().ToString(),
                Name = roleName
            };

            _dbContext.Roles.Add(newRole);
            await _dbContext.SaveChangesAsync();
            
            return true;
        }

        public async Task<bool> RemoveRoleAsync(string roleName)
        {
            if (roleName == "admin" || roleName == "employee")
                return false;

            var role = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
            if (role == null)
                return false;

            _dbContext.Roles.Remove(role);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EditUserRolesAsync(EditUserRolesModel model)
        {
             var user = await _dbContext.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.Id == model.UserId);

            if (user == null)
                return false;

            if (model.RoleIdsToRemove != null)
            {
                foreach (var roleId in model.RoleIdsToRemove)
                {
                   await RemoveFromRoleAsync(user.Id, roleId);
             }
            }

            if (model.RoleIdsToAdd != null)
            {
                foreach (var roleId in model.RoleIdsToAdd)
                {
                    await AddToRoleAsync(user.Id, roleId);
                }
            }

         return true;
}

         public async Task<IList<string>> GetAllRolesAsync()
        {
            return await _dbContext.Roles.Select(r => r.Name).ToListAsync();
        }

        public async Task<Users> FindByNameAsync(string userName)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(x => x.UserName == userName);
        }

        public async Task<IList<string>> GetRolesAsync(string userId)
        {
            var userRoles = await ( 
                    from ur in _dbContext.UserRoles
                    join r in _dbContext.Roles on ur.RoleId equals r.Id
                    where ur.UserId == userId
                    select r.Name
                ).ToListAsync();
            return userRoles;
        }

   public async Task<bool> AddToRoleAsync(string userId, string roleName)
{
    var user = await _dbContext.Users.FindAsync(userId);
    var role = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Name == roleName);

    if (user == null || role == null)
        return false;

    if (!user.UserRoles.Any(ur => ur.RoleId == role.Id))
    {
        user.UserRoles.Add(new UserRoles { UserId = userId, RoleId = role.Id });
        await _dbContext.SaveChangesAsync();
        return true;
    }

    return false;
}

public async Task<bool> RemoveFromRoleAsync(string userId, string roleName)
{
    var userRole = await _dbContext.UserRoles
        .Include(ur => ur.Role)
        .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.Role.Name == roleName);

    if (userRole != null)
    {
        _dbContext.UserRoles.Remove(userRole);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    return false;
}
}