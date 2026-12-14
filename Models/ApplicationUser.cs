using Microsoft.AspNetCore.Identity;

namespace aspnetWebApp.Pages;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = "";
    public string Bio { get; set; } = "";
}