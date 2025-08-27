using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using Models;
using Persistence;
using Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add the in-memory database context to the DI container
builder.Services.AddDbContext<TodoContext>(options =>
    options.UseInMemoryDatabase("TodoDb"));
builder.Services.AddScoped<ITodoContext>(sp => sp.GetRequiredService<TodoContext>());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Custom middleware for request logging
app.UseRequestLogging();
// Custom middleware for response time header
app.Us3R3zponz3T1m3H34d3r();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/todos", async (ITodoContext db) => await db.Todos.ToListAsync())
    .WithName("GetAllTodos")
    .WithOpenApi();

app.MapGet("/todos/{id:int}", async (int id, ITodoContext db) =>
{
    var todo = await db.Todos.FindAsync(id);
    return todo is not null ? Results.Ok(todo) : Results.NotFound();
})
.WithName("GetTodoById")
.WithOpenApi();

app.MapPost("/todos", async (TodoItem todo, ITodoContext db) =>
{
    db.Todos.Add(todo);
    await db.SaveChangesAsync();
    return Results.Created($"/todos/{todo.Id}", todo);
})
.WithName("CreateTodo")
.WithOpenApi();

app.MapPut("/todos/{id:int}", async (int id, TodoItem updated, ITodoContext db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();
    todo.Title = updated.Title;
    todo.IsComplete = updated.IsComplete;
    await db.SaveChangesAsync();
    return Results.NoContent();
})
.WithName("UpdateTodo")
.WithOpenApi();

app.MapDelete("/todos/{id:int}", async (int id, ITodoContext db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();
    db.Todos.Remove(todo);
    await db.SaveChangesAsync();
    return Results.NoContent();
})
.WithName("DeleteTodo")
.WithOpenApi();

app.Run(); 