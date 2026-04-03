using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Blazor.Application.ATXModels;
public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Empresa { get; set; }
    public byte ProfilePictures { get; set; }
}
