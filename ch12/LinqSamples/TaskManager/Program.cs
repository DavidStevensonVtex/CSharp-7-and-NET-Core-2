using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var tasks = new ConcurrentDictionary<Guid, TaskItem>();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/tasks", () =>
    Results.Ok(tasks.Values.OrderBy(task => task.Completed).ThenByDescending(task => task.CreatedAt)));

app.MapPost("/api/tasks", (CreateTaskRequest request) =>
{
    var title = request.Title?.Trim();
    if (string.IsNullOrWhiteSpace(title))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["title"] = ["A task title is required."]
        });
    }

    if (title.Length > 200)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["title"] = ["Task titles must be 200 characters or fewer."]
        });
    }

    var task = new TaskItem(Guid.NewGuid(), title, false, DateTimeOffset.UtcNow);
    tasks[task.Id] = task;
    return Results.Created($"/api/tasks/{task.Id}", task);
});

app.MapPut("/api/tasks/{id:guid}/complete", (Guid id) =>
{
    if (!tasks.TryGetValue(id, out var task))
    {
        return Results.NotFound();
    }

    var updatedTask = task with { Completed = !task.Completed };
    tasks[id] = updatedTask;
    return Results.Ok(updatedTask);
});

app.MapDelete("/api/tasks/{id:guid}", (Guid id) =>
    tasks.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound());

app.Run();

record CreateTaskRequest(string? Title);
record TaskItem(Guid Id, string Title, bool Completed, DateTimeOffset CreatedAt);
