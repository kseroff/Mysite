namespace MySite.Core.Models.Database;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

public class UserRoles
{
    public string UserId { get; set; }
    public Users User { get; set; }
    public string RoleId { get; set; }
    public Roles Role { get; set; }
}
