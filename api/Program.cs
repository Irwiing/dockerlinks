using DockerLinks.Api.Data;
using DockerLinks.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(AppDbContext.BuildConnectionString()));

var app = builder.Build();

// Aplica as migrations pendentes de forma previsível a cada start (idempotente:
// se o schema já está atualizado, não faz nada) e semeia alguns links de
// exemplo para facilitar a demonstração em aula.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Links.Any())
    {
        db.Links.AddRange(
            new Link { Title = "GitHub", Url = "https://github.com/" },
            new Link { Title = "Docker", Url = "https://docker.com/" },
            new Link { Title = "Faculdade", Url = "https://example.com/" }
        );
        db.SaveChanges();
    }
}

app.MapGet("/", () => new { message = "DockerLinks API" });

app.MapGet("/health", () => Results.Ok());

app.MapGet("/api/links", async (AppDbContext db) =>
    await db.Links.OrderBy(l => l.CreatedAt).ToListAsync());

app.MapGet("/api/links/{id:int}", async (int id, AppDbContext db) =>
    await db.Links.FindAsync(id) is { } link ? Results.Ok(link) : Results.NotFound());

app.MapPost("/api/links", async (CreateLinkRequest request, AppDbContext db) =>
{
    var link = new Link { Title = request.Title, Url = request.Url };
    db.Links.Add(link);
    await db.SaveChangesAsync();
    return Results.Created($"/api/links/{link.Id}", link);
});

app.MapDelete("/api/links/{id:int}", async (int id, AppDbContext db) =>
{
    var link = await db.Links.FindAsync(id);
    if (link is null) return Results.NotFound();

    db.Links.Remove(link);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapPost("/api/links/{id:int}/click", async (int id, AppDbContext db) =>
{
    var link = await db.Links.FindAsync(id);
    if (link is null) return Results.NotFound();

    link.ClickCount++;
    await db.SaveChangesAsync();
    return Results.Ok(new { url = link.Url });
});

app.Run();

record CreateLinkRequest(string Title, string Url);
