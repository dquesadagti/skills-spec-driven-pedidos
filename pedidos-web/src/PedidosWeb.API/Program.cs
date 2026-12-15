using PedidosWeb.Application;
using PedidosWeb.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AgregarAplicacion();
builder.Services.AgregarInfraestructura();

var app = builder.Build();

app.UseExceptionHandler();
app.MapControllers();

app.Run();
