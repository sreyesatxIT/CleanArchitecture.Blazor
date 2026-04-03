using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitecture.Blazor.Application.Features.Contacts.Commands.AddEdit;
public interface IContactCommandRepository
{
    Task<Contact?> GetByIdAsync(int id, CancellationToken ct);
    Task<int> InsertAsync(Contact contact, CancellationToken ct);
    Task UpdateAsync(Contact contact, CancellationToken ct);
}