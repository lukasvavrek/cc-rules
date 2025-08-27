# Minimal .NET 8 To-Do API

This repository contains a minimal ASP.NET Core 8 Web API for managing a to-do list using in-memory storage.

## Prerequisites

* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Getting Started

```bash
# Restore dependencies (none beyond SDK references)
dotnet restore

# Run the API (HTTPS + Swagger UI enabled by default)
dotnet run
```

Once running, open https://localhost:5001/swagger to explore the endpoints.

## Endpoints

| Method | Route            | Description           |
|-------:|------------------|-----------------------|
| GET    | /todos           | List all to-dos       |
| GET    | /todos/{id}      | Get a single to-do    |
| POST   | /todos           | Create new to-do      |
| PUT    | /todos/{id}      | Update existing to-do |
| DELETE | /todos/{id}      | Delete to-do          |

All data is kept in an in-memory `List<TodoItem>` and will be lost when the application stops.

---

Created with ♥ using .NET 8 Minimal APIs. 