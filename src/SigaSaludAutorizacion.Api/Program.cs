using SigaSaludAutorizacion.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

SigaSaludAutorizacion.Infrastructure.DependencyInjection.AddInfrastructure(
	builder.Services,
	builder.Configuration);

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();


