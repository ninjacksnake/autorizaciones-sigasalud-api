using SigaSaludAutorizacion.Infrastructure;

using SigaSaludAutorizacion.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

SigaSaludAutorizacion.Infrastructure.DependencyInjection.AddInfrastructure(
	builder.Services,
	builder.Configuration
);

builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();


