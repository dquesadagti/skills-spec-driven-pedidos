# AGENTS.md

## Proyecto
Portal web "Pedidos" para vendedores: API REST en ASP.NET Core (.NET 10) con Clean Architecture.
Los pedidos son datos de ejemplo en memoria (sin base de datos).

## Comandos
Desde `pedidos-web/`:
- Compilar: `dotnet build`
- Testear: `dotnet test`
- Ejecutar la API: `dotnet run --project src/PedidosWeb.API` (http://localhost:5080)

## Arquitectura y estilo
- Domain: entidades y enums (`Pedidos/`). Application: servicios, DTOs, `Result` y `Messages/`. Infrastructure: repositorios y datos en memoria. API: controllers delgados.
- Dependencias: API → Application e Infrastructure; Infrastructure → Application → Domain.
- Nombres de clases, métodos y mensajes en español; enums con prefijo `Enum`; métodos async terminan en `Async`.
- Dinero: `decimal` (colones). Fechas: `DateOnly`.
- Errores de negocio: `Result<T>` con `Error` (código `Pedido.Xxx`) definido en `Application/Messages/`; el controller los traduce con `ResultadoHttpHelper` a `ProblemDetails` con extensión `codigo`.
- Namespaces file-scoped, nullable activo, warnings como errores; versiones de paquetes en `Directory.Packages.props`.

## Tests
- xUnit en `tests/PedidosWeb.UnitTests/`, agrupados por funcionalidad (`Pedidos/`).
- Se prueban los servicios de Application con un fake manual del repositorio (`Common/PedidoRepositoryFake.cs`). No se usan librerías de mocks.
- Nombres: `Metodo_Condicion_Resultado`.

## Seguridad
- Nunca escribir secretos, claves ni credenciales en el código ni en archivos versionados.

## Reglas de trabajo
- Toda funcionalidad parte de una spec aprobada en `specs/<historia>/spec.md`.
- Un test xUnit por criterio de aceptación.
- No hacer commit sin tests en verde.
- Preguntar antes de modificar cualquier archivo.
- Avanzar en pasos pequeños y revisables; al terminar, resumir los archivos modificados y qué cambió en cada uno.
- No ejecutar commit, push, merge ni rebase: los hace el desarrollador.
