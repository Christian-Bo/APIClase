// ============================================================
//  SaludoController.cs
//  Proyecto: ApiPrueba  |  .NET 10  |  ASP.NET Core Web API
// ============================================================
//
//  ¿Qué es un Controller?
//  Un Controller es una clase que RECIBE las peticiones HTTP
//  que llegan a nuestra API y devuelve una respuesta.
//  Es como el "recepcionista" de tu aplicación web.
//
// ============================================================

using Microsoft.AspNetCore.Mvc;   // Necesario para [ApiController], [Route], etc.

namespace ApiPrueba.Controller     // El "namespace" organiza el código en carpetas lógicas
{
    // -------------------------------------------------------
    // ATRIBUTOS DEL CONTROLLER
    // Los atributos (entre corchetes) le dicen a .NET cómo
    // debe comportarse esta clase.
    // -------------------------------------------------------

    [ApiController]
    // ^ Le dice a .NET: "Esta clase es un controller de API".
    //   Habilita validaciones automáticas y otras funciones.

    [Route("api/[controller]")]
    // ^ Define la URL base para todos los métodos de aquí.
    //   [controller] se reemplaza por el nombre de la clase
    //   sin la palabra "Controller".
    //   Resultado: las rutas empiezan con /api/saludo

    public class SaludoController : ControllerBase
    //                              ^ ControllerBase es la clase
    //                                "padre" que nos da métodos
    //                                como Ok(), NotFound(), etc.
    {
        // ---------------------------------------------------
        // DATOS DE EJEMPLO (simulan una base de datos)
        // En un proyecto real, estos datos vendrían de una
        // base de datos real (SQL Server, MySQL, etc.)
        // ---------------------------------------------------

        private static List<string> _nombres = new List<string>
        {
            "Ana",
            "Carlos",
            "Sofía",
            "Diego"
        };


        // ===================================================
        // MÉTODO GET  →  Leer / Consultar
        // URL: GET /api/saludo
        // ===================================================
        [HttpGet]
        public IActionResult ObtenerSaludos()
        {
            // IActionResult nos permite devolver diferentes
            // tipos de respuestas HTTP (200, 404, 400, etc.)

            // Ok(dato) → devuelve código HTTP 200 + el dato
            return Ok(_nombres);

            // El cliente recibirá algo así:
            // ["Ana", "Carlos", "Sofía", "Diego"]
        }


        // ===================================================
        // MÉTODO GET con parámetro  →  Buscar uno específico
        // URL: GET /api/saludo/Ana
        //
        // {nombre} es un "parámetro de ruta": viene en la URL
        // ===================================================
        [HttpGet("{nombre}")]
        public IActionResult ObtenerSaludo(string nombre)
        {
            // Buscamos el nombre en la lista (ignorando mayúsculas)
            bool existe = _nombres.Any(n =>
                n.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (!existe)
            {
                // NotFound() → devuelve código HTTP 404
                return NotFound($"No encontré a '{nombre}' en la lista.");
            }

            // Si lo encontró, devuelve el saludo personalizado
            return Ok($"¡Hola, {nombre}! Bienvenido/a a la API 👋");
        }


        // ===================================================
        // MÉTODO POST  →  Crear / Agregar
        // URL: POST /api/saludo
        //
        // [FromBody] significa que el dato viene en el
        // CUERPO de la petición (body), no en la URL.
        // ===================================================
        [HttpPost]
        public IActionResult AgregarNombre([FromBody] string nuevoNombre)
        {
            // Validamos que no llegue vacío
            if (string.IsNullOrWhiteSpace(nuevoNombre))
            {
                // BadRequest() → código HTTP 400 (petición incorrecta)
                return BadRequest("El nombre no puede estar vacío.");
            }

            // Validamos que no esté repetido
            bool yaExiste = _nombres.Any(n =>
                n.Equals(nuevoNombre, StringComparison.OrdinalIgnoreCase));

            if (yaExiste)
            {
                return BadRequest($"'{nuevoNombre}' ya existe en la lista.");
            }

            // Lo agregamos a la lista
            _nombres.Add(nuevoNombre);

            // CreatedAtAction() → código HTTP 201 (creado exitosamente)
            // También indica la URL donde se puede consultar el nuevo recurso
            return CreatedAtAction(
                nameof(ObtenerSaludo),          // Acción para consultar el nuevo recurso
                new { nombre = nuevoNombre },    // Parámetros de esa acción
                $"'{nuevoNombre}' fue agregado exitosamente."
            );
        }


        // ===================================================
        // MÉTODO PUT  →  Actualizar / Modificar
        // URL: PUT /api/saludo/Ana
        //
        // Recibe el nombre a cambiar en la URL
        // y el nombre nuevo en el body
        // ===================================================
        [HttpPut("{nombreActual}")]
        public IActionResult ActualizarNombre(string nombreActual, [FromBody] string nombreNuevo)
        {
            // Buscamos el nombre original
            int indice = _nombres.FindIndex(n =>
                n.Equals(nombreActual, StringComparison.OrdinalIgnoreCase));

            if (indice == -1)
            {
                return NotFound($"No encontré '{nombreActual}' para actualizar.");
            }

            if (string.IsNullOrWhiteSpace(nombreNuevo))
            {
                return BadRequest("El nombre nuevo no puede estar vacío.");
            }

            // Actualizamos el nombre en esa posición
            _nombres[indice] = nombreNuevo;

            // Ok() → código HTTP 200 con mensaje de confirmación
            return Ok($"Nombre actualizado: '{nombreActual}' → '{nombreNuevo}'");
        }


        // ===================================================
        // MÉTODO DELETE  →  Eliminar / Borrar
        // URL: DELETE /api/saludo/Ana
        //
        // {nombre} viene en la URL, igual que en el GET
        // ===================================================
        [HttpDelete("{nombre}")]
        public IActionResult EliminarNombre(string nombre)
        {
            // Buscamos el nombre
            string? encontrado = _nombres.FirstOrDefault(n =>
                n.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (encontrado == null)
            {
                return NotFound($"No encontré '{nombre}' para eliminar.");
            }

            // Lo eliminamos de la lista
            _nombres.Remove(encontrado);

            // NoContent() → código HTTP 204 (éxito, sin contenido que devolver)
            return NoContent();
        }
    }
}

// ============================================================
//  RESUMEN DE CÓDIGOS HTTP QUE USAMOS:
//
//   200 OK          → Todo salió bien, aquí está el dato
//   201 Created     → Se creó el recurso exitosamente
//   204 No Content  → Se procesó bien, pero no hay nada que devolver
//   400 Bad Request → El cliente mandó datos incorrectos
//   404 Not Found   → No se encontró lo que buscaba
//
//  RESUMEN DE MÉTODOS HTTP (CRUD):
//
//   GET     → Read   (Leer/Consultar)
//   POST    → Create (Crear/Agregar)
//   PUT     → Update (Actualizar/Modificar)
//   DELETE  → Delete (Eliminar/Borrar)
// ============================================================
