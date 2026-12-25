using System;
using System.Collections.Generic;
using System.Text;
using Domain.Users;

namespace Application.Abstractions.Authentication;

internal interface IUserService
{
    Task<Guid> RegisterAsync(User user, 
        string password, 
        string role, 
        CancellationToken cancellationToken);

    Task<User?> GetByIdAsync(
        Guid id, 
        CancellationToken cancellationToken);
}
