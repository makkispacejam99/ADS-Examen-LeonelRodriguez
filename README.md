# Sistema POS para Salón de Belleza

## Datos del proyecto

| Dato | Valor |
| --- | --- |
| Proyecto | Sistema POS para Salón de Belleza (`SalonPos`) |
| Estudiante | Guido Leonel Rodriguez Olvia |
| Número de cuenta | 123270018 |
| Asignatura | Análisis y Diseño de Sistemas |
| Catedrático | Ing. Edwin Orlando Franco Gavarrete |
| Tablero de Trello | <https://trello.com/invite/b/6b17344bb000291f80e4b305/ATTI3e5922309a96a2336ffc7bcec970917c1CCC774D/ads-salon-de-belleza-pos-leonelrodriguez> |

## Descripción

Sistema POS (Punto de Venta) de un salón de belleza. Desde una sola aplicación PWA se atiende el mostrador y se organiza el día de los estilistas.

EL sistema puede:

- Agendar citas con uno o varios servicios, asignar estilista y controlar el estado de cada turno.
- Cobrar un servicio o una venta directa, generar el comprobante y anular una factura dejando el motivo registrado.
- Administrar clientes, categorías, servicios, estilistas y horarios.
- Llevar el inventario: productos, proveedores, reposiciones y alertas de stock bajo.
- Ver reportes de ventas, citas y cancelaciones, y exportarlos a Excel o PDF.
- Entrar con cuatro roles distintos (Administrador, Gerente, Recepción y Estilista). Cada rol ve solo lo que le toca.

La API se protege con JWT. El frontend guarda el token en `sessionStorage` y cierra la sesión sola tras 30 minutos sin actividad.

## Tecnologías

| Capa | Recursos Utilizados |
| --- | --- |
| Backend | ASP.NET Core Web API, .NET 10, C#, Entity Framework Core (Code First) |
| Base de datos | SQL Server Express |
| Seguridad | JWT (HS256), contraseñas con PBKDF2-SHA256 y 100 000 iteraciones, rate limiting, CORS restringido |
| Frontend | Vue 3, Vite 8, CSS Vanilla |
| Exportaciones | ExcelJS y jsPDF + html2canvas, cargados solo cuando se piden |
| Control de versiones | Git y GitHub |

## Requisitos 

- .NET SDK 10.0.
- SQL Server Express corriendo localmente.
- Node.js 22.18 o superior y npm.
- Visual Studio, VS Code o VSCodium.
- La herramienta `dotnet-ef`, que se restaura sola desde `Backend/dotnet-tools.json`.

## Estructura del repositorio

```
Backend/
  SalonPos_Backend/            API: controladores, middleware, Program.cs, appsettings
  SalonPos_Backend.Data/       DbContext, modelos, mapeos y migraciones
  SalonPos_Backend.Logic/      Servicios, reglas de dominio, DTO e interfaces
  dotnet-tools.json            Herramienta dotnet-ef
Frontend/
  src/components/              Pantallas por sección (agenda, catálogo, caja, gestión...)
  src/composables/             Lógica reutilizable de los formularios
  src/services/                Llamadas a la API
  src/styles/                  Hojas de estilo separadas por sección
  src/utils/                   Cálculos y textos compartidos
  .env.example                 Plantilla de variables de entorno
Screenshots/                   Capturas del sistema
README.md                      Este archivo
```

La solución de .NET está en `Backend/SalonPos_Backend/SalonPos_Backend.slnx`.

## Cómo configurar la conexión de la DB

Importante: **la cadena de conexión no está en el repositorio**. sto se hace a propósito, por buenas practicas de seguridad  y proteger credenciales. La API arma la conexión en `Backend/SalonPos_Backend.Data/DependencyInjection.cs` y lee la clave `ConnectionStrings:DefaultConnection`; si no la encuentra, no arranca y avisa con un mensaje claro.

Se debe utilizar User Secrets. El proyecto ya trae su `UserSecretsId`, así que solo hay que abrir una terminal en `Backend/SalonPos_Backend` y guardar los valores:

```bash
cd Backend/SalonPos_Backend

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\\SQLEXPRESS;Database=SalonPosDb;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet user-secrets set "Jwt:Key" "una-clave-larga-de-al-menos-32-bytes"
dotnet user-secrets set "Jwt:Issuer" "SalonPos_Backend"
dotnet user-secrets set "Jwt:Audience" "SalonPos_Frontend"
dotnet user-secrets set "Jwt:ExpirationMinutes" "480"
```

Si tiene otro servidor o instancia, puede revisar la siguiente documentación de la estructura:

| Cadena | Uso |
| --- | --- |
| `Server=localhost\SQLEXPRESS` | Instancia de SQL Server. Si usás LocalDB, sería `(localdb)\MSSQLLocalDB` |
| `Database=SalonPosDb` | Nombre de la base. `database update` la crea si no existe |
| `Trusted_Connection=True` | Entra con tu usuario de Windows, sin usuario ni contraseña de SQL |
| `TrustServerCertificate=True` | Evita el error de certificado en instalaciones locales de Express |

Si prefiere no usar User Secrets, hay dos alternativas que funcionan igual:

1. Variables de entorno (Para pruebas y desarrollo):

   ```bash
   ConnectionStrings__DefaultConnection="Server=localhost\\SQLEXPRESS;Database=SalonPosDb_Pruebas;Trusted_Connection=True;TrustServerCertificate=True;"
   ```

2. `appsettings.Development.json` local con la sección `ConnectionStrings`. Ese archivo no se debe subir, agregalo a `.gitignore`.

`Jwt:Key` también es obligatoria y tiene que tener 32 bytes o más. Si falta o es corta, la API se detiene al arrancar, a propósito.

### Otras claves JWT a revisar

| Clave | Valor por omisión | Para qué |
| --- | --- | --- |
| `Cors:AllowedOrigins` | `http://localhost:5173`, `https://localhost:5173`, `https://localhost:7093` | Orígenes que pueden llamar a la API |
| `Jwt:ExpirationMinutes` | `480` | Cuánto dura el token |
| `Jwt:Issuer` | `SalonPos_Backend` | Emisor del token |
| `Jwt:Audience` | `SalonPos_Frontend` | Audiencia del token |

## ¿Como ejecutar el proyecto?

### 1. Clona el repositorio

```bash
git clone <url-del-repositorio>
cd ADS-Examen-LeonelRodriguez
```

### 2. Prepará la base y levantá la API

```bash
cd Backend
dotnet tool restore
dotnet restore SalonPos_Backend/SalonPos_Backend.csproj
dotnet ef database update --project SalonPos_Backend.Data --startup-project SalonPos_Backend
cd SalonPos_Backend
dotnet run
```

`database update` crea la base y aplica las 12 migraciones en orden. La API queda escuchando en `http://localhost:5258`, Swagger está en `http://localhost:5258/swagger` para probar los endpoints con el botón *Authorize*.

Importante: levantar con http y no https

### 3. Levantá Vue (Previamente debe estar instalado node.js)

En otra terminal, desde la raíz:

```bash
cd Frontend
cp .env.example .env
npm install
npm run dev
```

Ese `.env` solo tiene una línea, la dirección de la API:

```
VITE_API_URL=http://localhost:5258
```

Abrir `http://localhost:5173` y vera la pantalla de Login.

### 4. Levanta la version de produccion (Opcional)

```bash
npm run build --prefix Frontend
```

El resultado queda en `Frontend/dist`.

## Endpoints

Todo cuelga de `/api`. Salvo el login, cada llamada necesita `Authorization: Bearer <token>`.

### Autenticación

| Método | Ruta | Quién entra | Qué hace |
| --- | --- | --- | --- |
| POST | `/api/auth/login` | Público | Devuelve el token. Máximo 10 intentos por minuto |

### Citas

| Método | Ruta | Quién entra | Qué hace |
| --- | --- | --- | --- |
| GET | `/api/appointments?date=&stylistId=&clientId=` | Autenticado | Lista citas con filtros |
| GET | `/api/appointments/{id}` | Autenticado | Detalle de una cita |
| POST | `/api/appointments` | Autenticado | Crea la cita con sus servicios |
| PATCH | `/api/appointments/{id}/status` | Autenticado | Cambia el estado |
| DELETE | `/api/appointments/{id}` | Admin, Gerente | Elimina la cita |

### Clientes

| Método | Ruta | Quién entra | Qué hace |
| --- | --- | --- | --- |
| GET | `/api/clients?search=` | Admin, Gerente, Recepción | Lista o busca |
| GET | `/api/clients/{id}` | Admin, Gerente, Recepción | Detalle |
| POST | `/api/clients` | Admin, Gerente, Recepción | Crea |
| PUT | `/api/clients/{id}` | Admin, Gerente, Recepción | Actualiza |
| DELETE | `/api/clients/{id}` | Admin, Gerente, Recepción | Desactiva |

### Categorias

| Método | Ruta | Quién entra | Qué hace |
| --- | --- | --- | --- |
| GET | `/api/categories?search=` | Autenticado | Lista categorías |
| GET | `/api/categories/{id}` | Autenticado | Detalle |
| POST | `/api/categories` | Admin, Gerente | Crea |
| PUT | `/api/categories/{id}` | Admin, Gerente | Actualiza |
| DELETE | `/api/categories/{id}` | Admin, Gerente | Elimina |
| GET | `/api/services?categoryId=&search=` | Autenticado | Lista servicios |
| GET | `/api/services/{id}` | Autenticado | Detalle |
| POST | `/api/services` | Admin, Gerente | Crea |
| PUT | `/api/services/{id}` | Admin, Gerente | Actualiza |
| DELETE | `/api/services/{id}` | Admin, Gerente | Elimina |
| GET | `/api/stylists?search=` | Autenticado | Lista estilistas |
| GET | `/api/stylists/{id}` | Autenticado | Detalle |
| POST | `/api/stylists` | Admin, Gerente | Crea |
| PUT | `/api/stylists/{id}` | Admin, Gerente | Actualiza |
| DELETE | `/api/stylists/{id}` | Admin, Gerente | Elimina |
| GET | `/api/schedules?stylistId=` | Autenticado | Lista horarios |
| GET | `/api/schedules/{id}` | Autenticado | Detalle |
| POST | `/api/schedules` | Admin, Gerente | Crea |
| PUT | `/api/schedules/{id}` | Admin, Gerente | Actualiza |
| DELETE | `/api/schedules/{id}` | Admin, Gerente | Elimina |

### Inventario

| Método | Ruta | Quién entra | Qué hace |
| --- | --- | --- | --- |
| GET | `/api/stock/products?category=&onlyActive=` | Admin, Gerente, Recepción | Lista productos |
| GET | `/api/stock/products/low-stock` | Admin, Gerente | Productos en el mínimo |
| POST | `/api/stock/products` | Admin, Gerente | Crea producto |
| PUT | `/api/stock/products/{productId}` | Admin, Gerente | Actualiza producto |
| POST | `/api/stock/products/{productId}/adjust-stock` | Admin, Gerente | Ajusta existencias |
| GET | `/api/stock/suppliers` | Admin, Gerente | Lista proveedores |
| POST | `/api/stock/suppliers` | Admin, Gerente | Crea proveedor |
| PUT | `/api/stock/suppliers/{supplierId}` | Admin, Gerente | Actualiza proveedor |
| GET | `/api/stock/restocks` | Admin, Gerente | Lista reposiciones |
| POST | `/api/stock/restocks` | Admin, Gerente | Registra reposición |
| POST | `/api/stock/restocks/{restockId}/receive` | Admin, Gerente | Recibe reposición |

### Caja y facturación

| Método | Ruta | Quién entra | Qué hace |
| --- | --- | --- | --- |
| GET | `/api/billing/sales?status=&paymentMethod=&fromDate=&toDate=&search=&stylistId=&type=` | Admin, Gerente, Recepción | Historial de ventas |
| POST | `/api/billing/sales` | Admin, Gerente, Recepción | Registra la venta |
| GET | `/api/billing/sales/{saleId}` | Admin, Gerente, Recepción | Comprobante |
| POST | `/api/billing/sales/{saleId}/void` | Admin, Gerente, Recepción | Anula con motivo |
| POST | `/api/billing/appointments/{appointmentId}/cancel` | Admin, Gerente, Recepción | Cancela la cita con motivo |

### Reportes y usuarios

| Método | Ruta | Quién entra | Qué hace |
| --- | --- | --- | --- |
| GET | `/api/reports/summary?fromDate=&toDate=&paymentMethod=&stylistId=` | Admin, Gerente | Métricas del período |
| GET | `/api/reports/cancelled-appointments?fromDate=&toDate=&stylistId=&reason=&search=` | Admin, Gerente | Auditoría de cancelaciones |
| GET | `/api/users` | Administrador | Lista usuarios |
| GET | `/api/users/{id}` | Administrador | Detalle |
| POST | `/api/users` | Administrador | Crea |
| PUT | `/api/users/{id}` | Administrador | Actualiza |
| DELETE | `/api/users/{id}` | Administrador | Elimina |

## Cuando algo falla

El middleware `ExceptionHandlingMiddleware` responde siempre con el mismo formato: `{ "statusCode": 401, "message": "..." }`.

| Código | Cuándo aparece |
| --- | --- |
| 400 | Un dato no es válido o se rompe una regla de negocio |
| 401 | Falta el token, venció o las credenciales son incorrectas |
| 403 | El rol no tiene permiso para esa acción |
| 404 | El registro no existe |
| 429 | Pasaste los 10 intentos de inicio de sesión por minuto |
| 500 | Error inesperado; el detalle queda en el log del servidor |

La API además manda `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY` y `Referrer-Policy: no-referrer` en cada respuesta.

## Capturas

Inicio de sesión:

![Inicio de sesión](Screenshots/inicio.png)

Dashboard del administrador:

![Dashboard](Screenshots/dashboard.png)

Agenda de citas:

![Agenda](Screenshots/agenda.png)

Caja y facturación:

![Caja](Screenshots/caja.png)

Catálogo de servicios:

![Catálogo](Screenshots/catalogos.png)

Inventario:

![Inventario](Screenshots/inventario.png)

Gestión y reportes:

![Gestión](Screenshots/gestion.png)

Diagrama Entidad Relacion:

![Diagrama Entidad Relacion](Screenshots/diagrama.png)

## Tablero de Trello

Link al tablero de Trello:

<https://trello.com/invite/b/6b17344bb000291f80e4b305/ATTI3e5922309a96a2336ffc7bcec970917c1CCC774D/ads-salon-de-belleza-pos-leonelrodriguez>
