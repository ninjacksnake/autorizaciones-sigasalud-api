using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SigaSaludAutorizacion.Api.Extensions;
using SigaSaludAutorizacion.Api.Middleware;
using SigaSaludAutorizacion.Application;
using SigaSaludAutorizacion.Infrastructure;
using SigaSaludAutorizacion.Infrastructure.Identity;
using SigaSaludAutorizacion.Infrastructure.Persistence.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Configuration.GetValue<bool>("Database:AutoMigrate"))
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<SigaSaludAutorizacionDbContext>();
    await dbContext.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("SeedAdmin:Enabled"))
{
    await IdentitySeeder.SeedAdministratorAsync(app.Services, builder.Configuration);
}

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("OpenApi:Enabled"))
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
