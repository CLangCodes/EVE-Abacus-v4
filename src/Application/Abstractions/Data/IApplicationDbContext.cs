using Domain.Industry;
using Domain.Todos;
using Domain.Users;
using Microsoft.EntityFrameworkCore;


namespace Application.Abstractions.Data;

public interface IApplicationDbContext
{
    DbSet<User> EAUsers { get; }
    DbSet<Blueprint> Blueprints { get; }
    DbSet<TodoItem> TodoItems { get; }


    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
