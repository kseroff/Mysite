namespace MySite.Core.Models.Database;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

public class Roles
{
    public string Id { get; set; }
    public string Name { get; set; }
    public List<UserRoles> UserRoles { get; set; }
}
