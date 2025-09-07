namespace MySite.Core.Models.Database;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

public class Users
{
    public string Id {get; set;}

    [Required]
    [MaxLength(100)]
    public string UserName {get; set;}

    public byte[] PasswordHash { get; set; }
    public byte[] PasswordSalt { get; set; }
     public List<UserRoles> UserRoles { get; set; }
}
