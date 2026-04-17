var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () =>
{
    return Results.Json(new
    {
        message = "API is running"
    });
});

app.MapGet("/health", () =>
{
    return Results.Json(new
    {
        message = "healthy"
    });
});

app.MapGet("/me", () =>
{
    return Results.Json(new
    {
        name = "Olawale Abosede Kikelomo",
        email = "abosedekikelomo408@gmail.com",
        github = "https://github.com/kiki-eng"
    });
});

app.Run("http://127.0.0.1:5000");
