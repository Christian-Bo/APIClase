// ============================================================
//  Program.cs  –  Punto de entrada de la aplicación
//  Aquí configuramos y arrancamos el servidor web.
// ============================================================

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------
// REGISTRO DE SERVICIOS
// Aquí le decimos a .NET qué "herramientas" necesita
// nuestra aplicación.
// -------------------------------------------------------

// Habilita el uso de Controllers en la aplicación
// (necesario para que SaludoController funcione)
builder.Services.AddControllers();

// Agrega soporte para OpenAPI / Swagger
// (genera documentación automática de la API)
builder.Services.AddOpenApi();

// -------------------------------------------------------
// CONSTRUCCIÓN DE LA APLICACIÓN
// -------------------------------------------------------
var app = builder.Build();

// -------------------------------------------------------
// PIPELINE DE PETICIONES
// Aquí configuramos qué ocurre con cada petición HTTP.
// El orden importa: se ejecuta de arriba hacia abajo.
// -------------------------------------------------------

// Solo en modo desarrollo, habilita la documentación Swagger
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Redirige HTTP → HTTPS automáticamente
app.UseHttpsRedirection();

// Habilita el sistema de autorización (aunque no lo usemos aún)
app.UseAuthorization();

// Mapea automáticamente todos los Controllers que existan
// Esto es lo que hace que /api/saludo funcione
app.MapControllers();

// ¡Arranca el servidor y empieza a escuchar peticiones!
app.Run();
