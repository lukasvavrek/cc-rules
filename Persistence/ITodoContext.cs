using Microsoft.EntityFrameworkCore;
using Models;

namespace Persistence;

public interface ITodoContext
{
    DbSet<TodoItem> Todos { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
} 