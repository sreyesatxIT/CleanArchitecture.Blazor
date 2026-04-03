using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Blazor.Application.ATXModels.DTOUsuarios;

public class RolDTO
{
    public string Nombre { get; set; }       

    public override bool Equals(object o)
    {
        var other = o as RolDTO;
        return other?.Nombre == Nombre;
    }
    public override int GetHashCode() => Nombre.GetHashCode();
    public override string ToString()
    {
        return Nombre;
    }
}