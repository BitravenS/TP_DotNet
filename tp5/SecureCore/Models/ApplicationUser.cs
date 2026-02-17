using Microsoft.AspNetCore.Identity;
namespace SecureCore.Models;
public class CoreUser : IdentityUser
{
    public string? City { get; set; }
}
