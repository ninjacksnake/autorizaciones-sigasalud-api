using SigaSaludAutorizacion.Infrastructure;
using SigaSaludAutorizacion.Api.Middleware;
using SigaSaludAutorizacion.Api.Extensions;
using SigaSaludAutorizacion.Infrastructure.Identity;



var builder = WebApplication.CreateBuilder(args);

SigaSaludAutorizacion.Infrastructure.DependencyInjection.AddInfrastructure(
	builder.Services,
	builder.Configuration
);

builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("SeedAdmin:Enabled"))
{
   await IdentitySeeder.SeedAdministratorAsync(app.Services, builder.Configuration);
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();


