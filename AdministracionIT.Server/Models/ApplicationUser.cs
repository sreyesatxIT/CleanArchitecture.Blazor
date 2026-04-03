using Microsoft.AspNetCore.Identity;

namespace AdministracionIT.Server.Models;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Empresa { get; set; }
    public byte ProfilePictures { get; set; }
}
