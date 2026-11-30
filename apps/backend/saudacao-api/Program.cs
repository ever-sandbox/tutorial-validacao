var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:8080");
var app = builder.Build();

app.MapGet("/", () => "Ola do Hermes");
app.MapGet("/health", () => Results.Ok(new { status = "up" }));

app.Run();
