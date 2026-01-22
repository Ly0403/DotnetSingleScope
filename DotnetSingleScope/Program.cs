using DotnetSingletonScoped;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddHostedService<CronService>();

// Inject CustomService as scope from ICustomService
builder.Services.AddScoped<ICustomService, CustomService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<CustomMiddleware>();

// write a simple endpoint that returns "Hello World!"
app.MapGet("/", () => "Hello World!");

app.Run();
