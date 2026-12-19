var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/api/health", () => Results.Ok(new
{
    status = "ok",
    service = "CatalogPortal",
    version = "1.0.0"
}));

app.Run();
