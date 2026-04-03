using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.Blazor.Application.ATXModels.Login;
public class LoginResponse : Status
{
    public int exito { get; set; }
    public string correo { get; set; }
    public string token { get; set; }
    public string username { get; set; }
    public string nombre { get; set; }
    public object mensaje { get; set; }
    public string fechaexpiracion { get; set; }
}
