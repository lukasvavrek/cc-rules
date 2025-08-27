using Microsoft.EntityFrameworkCore;
using Models;

namespace Persistence;

public class TodoContext : DbContext, ITodoContext
{
    public TodoContext(DbContextOptions<TodoContext> options) : base(options) { }

    public DbSet<TodoItem> Todos => Set<TodoItem>();
} 