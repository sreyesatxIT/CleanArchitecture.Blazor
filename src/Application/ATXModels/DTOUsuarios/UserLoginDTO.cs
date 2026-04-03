using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Blazor.Application.ATXModels.DTOUsuarios;

public class UserLoginDTO
{
    public string UserName { get; set; } = null!;
    public string Password { get; set; } = null!;
}