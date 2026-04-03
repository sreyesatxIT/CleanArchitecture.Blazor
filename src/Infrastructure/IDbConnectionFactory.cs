using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CleanArchitecture.Blazor.Infrastructure;
public interface IDbConnectionFactory
{
    IDbConnection Create();
}