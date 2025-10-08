using System;
using Application.Abstractions.Auth;

namespace Application.Abstractions;

public interface IUnitOfWork
{

    IUsuarioService Usuarios { get; }
    IRolService Roles { get; }
    Task<int> SaveAsync();
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken ct = default);

}
