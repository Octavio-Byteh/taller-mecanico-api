# API Taller Mecánico

API REST para administrar un taller automotriz: clientes, vehículos, órdenes de servicio y reportes de ingresos.

Construida con **.NET 8**, **ASP.NET Core Web API**, **Entity Framework Core** y **SQL Server**, con pruebas unitarias en **xUnit**.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2016%2B-CC2927)
![xUnit](https://img.shields.io/badge/pruebas-xUnit-5E2CA5)

## ¿Qué resuelve?

En muchos talleres las órdenes se llevan en papel o en hojas de cálculo: se pierde el historial de cada auto, se cobra de memoria y no se sabe cuánto se facturó en el mes. Esta API cubre ese flujo:

1. Se registra al **cliente** y su **vehículo**.
2. Cuando el auto llega, se abre una **orden de servicio** con la falla reportada y el kilometraje.
3. La orden avanza por estados: `Recibida → EnDiagnostico → EnReparacion → Terminada → Entregada` (o `Cancelada`).
4. Se agregan los **conceptos**: mano de obra y refacciones. El total se calcula solo.
5. Se consulta el **historial** de cada vehículo y el **reporte de ingresos** por mes.

## Reglas del negocio

| Regla | Dónde se valida |
| --- | --- |
| Un vehículo solo puede tener una orden abierta a la vez | `OrdenService.CrearAsync` |
| El kilometraje de ingreso no puede ser menor al último registrado | `OrdenService.CrearAsync` |
| Los estados siguen un flujo fijo; no se pueden saltar pasos | `OrdenService.CambiarEstadoAsync` |
| No se puede terminar una orden sin conceptos cobrados | `OrdenService.CambiarEstadoAsync` |
| Una orden entregada o cancelada ya no se modifica | `OrdenService.AgregarDetalleAsync` |
| Las placas son únicas y se normalizan (`txa-12-34` → `TXA1234`) | `VehiculoService.CrearAsync` y restricción `UQ_Vehiculos_Placas` |

Todas están cubiertas por pruebas unitarias.

## Arquitectura

```
src/TallerMecanico.Api
├── Controllers/    Endpoints REST, sin lógica de negocio
├── Services/       Reglas del negocio (inyectadas por interfaz)
├── Data/           DbContext de Entity Framework Core
├── Models/         Entidades
├── DTOs/           Contratos de entrada y salida, con validaciones
├── Exceptions/     Excepciones del dominio
└── Middleware/     Manejo global de errores (ProblemDetails)
database/           Scripts de esquema, procedimientos almacenados y datos de prueba
tests/              Pruebas unitarias con xUnit y EF Core InMemory
```

Decisiones técnicas:

- **Controladores delgados.** Solo reciben la petición y llaman al servicio; las reglas viven en `Services/` y se prueban sin levantar el servidor.
- **Errores consistentes.** Un middleware convierte las excepciones del dominio en respuestas [ProblemDetails](https://datatracker.ietf.org/doc/html/rfc7807): `404` si no existe el registro y `400` si se rompe una regla.
- **Reportes en SQL Server.** Las agregaciones se hacen en procedimientos almacenados y la API los llama con `SqlQuery` parametrizado (sin riesgo de inyección SQL).
- **Consultas optimizadas.** Los listados proyectan directo a DTO, las lecturas usan `AsNoTracking` y los filtros por fecha son de rango para aprovechar los índices.
- **Reloj inyectable.** Las fechas salen de `TimeProvider`, así las pruebas controlan "la hora actual".

## Base de datos

Los scripts de `database/` crean todo desde cero:

| Script | Contenido |
| --- | --- |
| `01_esquema.sql` | Tablas, llaves foráneas, restricciones `CHECK` e índices |
| `02_procedimientos.sql` | `sp_ReporteIngresosMensuales` y `sp_ConceptosMasCobrados` |
| `03_datos_prueba.sql` | Clientes, vehículos y órdenes ficticios |

`sp_ReporteIngresosMensuales` devuelve los 12 meses aunque alguno no tenga ventas, y filtra por rango de fechas en lugar de `YEAR(FechaEntrega)` para que el índice `IX_OrdenesServicio_Estado_FechaEntrega` sí se use.

## Cómo ejecutarlo

Requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) y SQL Server (Express o Developer sirven).

1. Ejecuta los tres scripts de `database/` en orden desde SQL Server Management Studio.
2. Si tu servidor no es `localhost` con autenticación de Windows, cambia la cadena de conexión `Taller` en `src/TallerMecanico.Api/appsettings.json`. Por ejemplo, para SQL Express: `Server=localhost\SQLEXPRESS;...`
3. Levanta la API:

```bash
dotnet run --project src/TallerMecanico.Api
```

4. Abre `http://localhost:5080/swagger` para probar los endpoints. También puedes usar `TallerMecanico.Api.http` desde Visual Studio.

### Pruebas

```bash
dotnet test
```

Las pruebas usan una base de datos en memoria; no necesitan SQL Server.

## Endpoints

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/clientes?buscar=` | Lista clientes; filtra por nombre o teléfono |
| GET | `/api/clientes/{id}` | Obtiene un cliente |
| POST | `/api/clientes` | Registra un cliente |
| GET | `/api/clientes/{id}/vehiculos` | Vehículos del cliente |
| GET | `/api/vehiculos/{id}` | Obtiene un vehículo |
| POST | `/api/vehiculos` | Registra un vehículo |
| GET | `/api/vehiculos/{id}/historial` | Historial de órdenes del vehículo |
| GET | `/api/ordenes?estado=` | Lista órdenes; filtra por estado |
| GET | `/api/ordenes/{id}` | Orden con conceptos y total |
| POST | `/api/ordenes` | Abre una orden |
| POST | `/api/ordenes/{id}/detalles` | Agrega mano de obra o refacción |
| PATCH | `/api/ordenes/{id}/estado` | Cambia el estado de la orden |
| GET | `/api/reportes/ingresos-mensuales/{anio}` | Ingresos y órdenes entregadas por mes |

Ejemplo de error cuando se rompe una regla:

```json
{
  "status": 400,
  "title": "Regla de negocio no cumplida",
  "detail": "El vehículo TXA1234 ya tiene una orden abierta.",
  "instance": "/api/ordenes"
}
```

## Próximos pasos

- [ ] Frontend en Angular (https://github.com/Octavio-Byteh/taller-mecanico-web) para el mostrador del taller
- [ ] Autenticación con JWT y roles (recepción, mecánico, administrador)
- [ ] Endpoint para `sp_ConceptosMasCobrados`
- [ ] Contenedores con Docker Compose (API + SQL Server)
- [ ] Integración continua con GitHub Actions

## Autor

**Octavio Domínguez Gutiérrez** — Desarrollador Backend .NET
odgp13@live.com
