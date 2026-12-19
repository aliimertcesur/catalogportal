using CatalogPortal.Api.Domain;
using CatalogPortal.Api.Persistence;

var builder = WebApplication.CreateBuilder(args);
var dbPath = Environment.GetEnvironmentVariable("CATALOGPORTAL_DB_PATH") ?? "catalogportal.db";
var repository = new SqlitePortalRepository(dbPath);
PortalSeeder.SeedDefaults(repository);

builder.Services.AddSingleton(repository);

var app = builder.Build();
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
    await next();
});
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/health", () => Results.Ok(new
{
    status = "ok",
    service = "CatalogPortal",
    dotnet = Environment.Version.ToString(),
    version = "1.0.0"
}));

app.MapGet("/api/summary", (SqlitePortalRepository repo) =>
    Results.Ok(repo.GetSummary()));

app.MapGet("/api/staff", (string? department, string? query, SqlitePortalRepository repo) =>
    Results.Ok(repo.GetStaff(department, query)));

app.MapPost("/api/staff", (StaffMember payload, SqlitePortalRepository repo) =>
{
    var saved = repo.UpsertStaff(payload);
    return Results.Created($"/api/staff/{saved.StaffCode}", saved);
});

app.MapGet("/api/catalog", (string? division, string? query, SqlitePortalRepository repo) =>
    Results.Ok(repo.GetCatalog(division, query)));

app.MapPost("/api/catalog", (CatalogServiceItem payload, SqlitePortalRepository repo) =>
{
    var saved = repo.UpsertService(payload);
    return Results.Created($"/api/catalog/{saved.ServiceCode}", saved);
});

app.Run();
