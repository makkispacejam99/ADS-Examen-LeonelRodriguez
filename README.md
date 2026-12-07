# Sistema POS para Salón de Belleza

## Información del estudiante
* **Proyecto:** Sistema POS para Salón de Belleza (`SalonPos`)
* **Estudiante:** Guido Leonel Rodriguez Olvia
* **Número de cuenta:** 123270018
* **Asignatura:** Análisis y Diseño de Sistemas
* **Catedrático:** Ing. Edwin Orlando Franco Gavarrete

## Descripción del problema
Sistema de Punto de Venta (POS) y gestión de citas para un salón de belleza, diseñado para administrar clientes, estilistas, categorías de servicios, servicios, horarios, citas con múltiples servicios (maestro-detalle), roles de usuario con autenticación JWT, paginación y reportes multi-tabla.

## Tecnologías utilizadas
* **Backend:** ASP.NET Core Web API (.NET 9+), C#, Entity Framework Core (Code First)
* **Base de datos:** SQL Server Express
* **Frontend:** Vue.js
* **Control de versiones y planificación:** GitHub y Trello

## Requisitos previos
* .NET SDK (9.0 o superior)
* Visual Studio IDE
* SQL Server Express
* Node.js y npm

## Estructura del repositorio
* `backend/` — Solución .NET (`SalonPos_Backend.sln`) con los proyectos `SalonPos_Backend`, `SalonPos_Backend.Data` y `SalonPos_Backend.Logic`
* `frontend/` — Aplicación web en Vue.js
* `README.md` — Guía general de instalación y ejecución

## Cadena de conexión
La cadena de conexión se configura en `backend/SalonPos_Backend/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=SalonPosDb;Trusted_Connection=True;TrustServerCertificate=True;"
}