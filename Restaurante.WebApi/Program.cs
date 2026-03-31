var builder = WebApplication.CreateBuilder(args);

// Agregar servicios
builder.Services.AddControllers();

var app = builder.Build();

// Configurar rutas
app.MapControllers();

app.Run();