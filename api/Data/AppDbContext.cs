using DockerLinks.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DockerLinks.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Link> Links => Set<Link>();

    // A connection string nunca é fixa no código. Ela é montada a partir de
    // variáveis de ambiente, com valores padrão pensados para rodar a API
    // localmente (fora de container) contra um PostgreSQL também local.
    public static string BuildConnectionString()
    {
        var host = Environment.GetEnvironmentVariable("DATABASE_HOST") ?? "localhost";
        var port = Environment.GetEnvironmentVariable("DATABASE_PORT") ?? "5432";
        var database = Environment.GetEnvironmentVariable("DATABASE_NAME") ?? "dockerlinks";
        var user = Environment.GetEnvironmentVariable("DATABASE_USER") ?? "docker";
        var password = Environment.GetEnvironmentVariable("DATABASE_PASSWORD") ?? "docker";

        return $"Host={host};Port={port};Database={database};Username={user};Password={password}";
    }
}
