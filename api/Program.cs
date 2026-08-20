var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => new { message = "DockerLinks API" });

app.MapGet("/health", () => Results.Ok());

app.Run();
