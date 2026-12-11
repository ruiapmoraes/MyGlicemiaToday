using MyGlicemiaToday.Api.Endpoints;
using MyGlicemiaToday.Api.Tenancy;
using MyGlicemiaToday.Application;
using MyGlicemiaToday.Application.Common;
using MyGlicemiaToday.Infrastructure;
using MyGlicemiaToday.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<HttpTenantContext>();
builder.Services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<HttpTenantContext>());
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DatabaseSeeder.InicializarESeedAsync(dbContext);
}

app.UseHttpsRedirection();
app.MapStaticAssets();
app.UseMiddleware<TenantResolutionMiddleware>();

app.MapGlicemiaEndpoints();
app.MapFallbackToFile("index.html");

app.Run();

public partial class Program;
