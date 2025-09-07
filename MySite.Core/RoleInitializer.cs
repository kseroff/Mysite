using MySite.Core.Models.Database;
using Microsoft.EntityFrameworkCore;
using MySite.Core.Services;
using System.Threading.Tasks;

namespace MySite.Core
{
    public class RoleInitializer
    {
        private readonly ApplicationContext _context;
        private readonly IUserManager _userManager;

        public RoleInitializer(ApplicationContext context, IUserManager userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task InitializeAsync()
        {
            await EnsureRoles();
            await EnsureAdmin();
        }

        private async Task EnsureRoles()
        {
            if (!await _context.Roles.AnyAsync(r => r.Name == "admin"))
                await _context.Roles.AddAsync(new Roles { Id = Guid.NewGuid().ToString(), Name = "admin" });

            if (!await _context.Roles.AnyAsync(r => r.Name == "employee"))
                await _context.Roles.AddAsync(new Roles { Id = Guid.NewGuid().ToString(), Name = "employee" });

            await _context.SaveChangesAsync();
        }

        private async Task EnsureAdmin()
        {
            string adminUserName = "admin";
            string password = "Aa123456";

            var admin = await _context.Users.FirstOrDefaultAsync(u => u.UserName == adminUserName);
            if (admin == null)
            {
                admin = new Users { Id = Guid.NewGuid().ToString(), UserName = adminUserName };
                admin.PasswordSalt = _userManager.GenerateSalt();
                admin.PasswordHash = _userManager.HashPassword(password, admin.PasswordSalt);
                await _context.Users.AddAsync(admin);
                await _context.SaveChangesAsync();
            }

            if (!await IsInRoleAsync(admin.Id, "admin"))
            {
                var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "admin");
                if (adminRole != null)
                {
                    await _context.UserRoles.AddAsync(new UserRoles { UserId = admin.Id, RoleId = adminRole.Id });
                    await _context.SaveChangesAsync();
                }
            }
        }

        private async Task<bool> IsInRoleAsync(string userId, string roleName)
        {
            return await _context.UserRoles.AnyAsync(ur => ur.UserId == userId && ur.Role.Name == roleName);
        }
    }
}
