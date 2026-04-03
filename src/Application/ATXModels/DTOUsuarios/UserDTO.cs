using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Blazor.Application.ATXModels.DTOUsuarios;

public class UserDTO
{        
    public string UserName { get; set; }
    public string Email { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string LastName { get; set; } = null!;

    public string Empresa { get; set; } = null!;
    public string Password { get; set; }
}