# Plan HU-01 · Listar pedidos

## Context
El vendedor necesita `GET api/pedidos?cliente&estado&desde&hasta&pagina&tamanoPagina` (spec aprobada en `pedidos-web/specs/HU-01-listar-pedidos/spec.md`). Hoy solo existe `GET api/pedidos/{id}`. Proyecto nuevo (.NET 10, SDK-style, Clean Architecture, xUnit + fake manual, sin mocks). Los 45 pedidos viven en `Infrastructure/Persistence/PedidosEjemplo.cs`.

## Paso 0 (pedido por el usuario)
Guardar este plan en `pedidos-web/specs/HU-01-listar-pedidos/plan.md` (carpeta existente de la spec; el "listarpedidos" sin guion se interpreta como ese mismo directorio). Es lo primero que se hace al salir de plan mode, porque ahora solo puedo editar este archivo. Sin commit.

## Modo de ejecución (instrucciones del usuario)
- Implementar **de a un paso**, en este orden: (1) errores + DTO, (2) interfaz/repositorio + fake, (3) servicio + sus tests, (4) controller.
- Cada test lleva su ID en un comentario (`// CA-01` …), con nombre `Metodo_Condicion_Resultado`.
- Toda la lógica se prueba en `PedidoService` (Application); el controller solo traduce `Result` → HTTP con `ResultadoHttpHelper`, sin lógica.
- Al terminar **cada paso** ejecutar `dotnet test` (desde `pedidos-web/`) y mostrar el resultado; no avanzar si hay rojos inesperados (en TDD los tests del paso 3 nacen rojos y se muestran así antes de implementar).
- Sin commits.

## Enfoque (decisiones y porqué)
1. **Validación, filtrado, orden y paginación en `PedidoService`**; el repositorio solo expone `ObtenerTodosAsync`. Porque los tests de AGENTS.md prueban el servicio con un fake: si el filtro viviera en el repositorio, el fake tendría que reimplementarlo y los tests probarían el fake, no la regla. Trade-off: con una BD real habría que empujar el filtro al repositorio (hoy es fuera de alcance; lo registraría en un ADR corto).
2. **Entrada**: record `ListarPedidosFiltro` (Cliente?, Estado? como string, Desde?, Hasta?, Pagina=1, TamanoPagina=10) en `Application/DTOs/`. Salida: `Result<IReadOnlyList<PedidoDto>>`.
3. **Orden de validación** (la spec no define precedencia): fechas requeridas → rango → estado → paginación. Constantes para 10 y 50 (sin números mágicos), guard clauses, métodos privados cortos.
4. **Cliente**: `Contains(cliente, StringComparison.OrdinalIgnoreCase)` → ignora mayúsculas pero NO tildes (RN-01). Cliente vacío/espacios = sin filtro.
5. **Estado**: `Enum.TryParse(ignoreCase)` + `Enum.IsDefined`, para que `"1"` o `"99"` no pasen como válidos.

## Archivos por capa
| Capa | Archivo | Cambio |
|---|---|---|
| Domain | — | Sin cambios |
| Application | `Messages/PedidoErrores.cs` | +4 errores `Validacion`: `FechasRequeridas`, `RangoFechasInvalido`, `EstadoInvalido`, `PaginacionInvalida` (códigos y mensajes de la spec) |
| Application | `DTOs/ListarPedidosFiltro.cs` | Nuevo |
| Application | `Abstractions/Repositories/IPedidoRepository.cs` | +`ObtenerTodosAsync` |
| Application | `Services/Pedidos/IPedidoService.cs` | +`ListarAsync` |
| Application | `Services/Pedidos/PedidoService.cs` | Implementa validación + filtro AND + orden (Fecha desc, Id desc) + paginación; reutiliza `PedidoMapper.ADto` |
| Infrastructure | `Repositories/PedidoRepository.cs` | +`ObtenerTodosAsync` sobre `PedidosEjemplo.Todos` |
| API | `Pedidos/PedidosController.cs` | +`[HttpGet]` con query params (`DateOnly?`, `int pagina = 1`, `int tamanoPagina = 10`), reutiliza `ResultadoHttpHelper.ProblemaDesdeError`; 200 con lista, 400 con `ProblemDetails` |
| Tests | `Common/PedidoRepositoryFake.cs` | +`ObtenerTodosAsync` |
| Tests | `PedidosWeb.UnitTests.csproj` | +`ProjectReference` a Infrastructure para reutilizar `PedidosEjemplo.Todos` (45 pedidos reales, evita duplicar datos; la dirección de dependencia es válida) |
| Tests | `Pedidos/PedidoServiceListarTests.cs` | Nuevo, 17 tests (abajo) |

## Tests xUnit (uno por CA, `Metodo_Condicion_Resultado`)
Helper: `CrearServicio()` con `PedidoRepositoryFake(PedidosEjemplo.Todos)`; rango base 2026-09-01..2026-11-30.

| CA | Test | Verifica |
|---|---|---|
| 01 | `Listar_ClienteMonteverde_RetornaIds39_31_23_15_7` | 5 ids en orden |
| 02 | `Listar_EstadoCancelado_RetornaIds41_32_23_14_5` | |
| 03 | `Listar_EstadoCanceladoMinusculas_RetornaLosMismosQueCA02` | |
| 04 | `Listar_RangoOctubre_RetornaIds20_19_18_17` | |
| 05 | `Listar_DesdeIgualHasta_RetornaSoloId31` | límites inclusivos |
| 06 | `Listar_ClienteYEstado_RetornaIds39_31` | AND |
| 07 | `Listar_ClienteMonteverdeMinusculas_RetornaLosMismosQueCA01` | |
| 08 | `Listar_ClienteConYSinTilde_SinTildeVacioConTildeRetorna40_32_24_16_8` | dos llamadas |
| 09 | `Listar_ClienteNoExiste_RetornaListaVaciaExitosa` | `EsExitoso` + 0 |
| 10 | `Listar_SinPaginacion_RetornaIds45Al36` | defaults 1/10 |
| 11 | `Listar_Pagina5Tamano10_RetornaIds5_4_3_2_1` | |
| 12 | `Listar_SinFechas_RetornaFailFechasRequeridas` | |
| 13 | `Listar_SoloDesde_RetornaFailFechasRequeridas` | |
| 14 | `Listar_DesdeMayorQueHasta_RetornaFailRangoFechasInvalido` | |
| 15 | `Listar_EstadoFoo_RetornaFailEstadoInvalido` | |
| 16 | `Listar_PaginacionFueraDeRango_RetornaFailPaginacionInvalida` | `[Theory]` tamano 51, tamano 0, pagina 0 (un método por CA) |
| 17 | `Listar_Pagina6_RetornaListaVaciaExitosa` | |

Orden de implementación sugerido: TDD por bloques — escribir tests rojos → errores/DTO/interfaces → servicio → repositorio → controller.

## Riesgos
- **Fechas mal formadas / `pagina=abc`**: `[ApiController]` responde 400 automático (`ValidationProblemDetails` sin extensión `codigo`); la spec no lo cubre. Propongo dejarlo así y anotarlo; si se quiere `codigo`, hay que decidirlo aparte.
- **Normalización Unicode**: `librería` en forma descompuesta (NFD) no coincidiría; se acepta (comparación ordinal), es lo más cercano a RN-01.
- **Precedencia de errores** no especificada (ver enfoque 3); confirmar con quien aprobó la spec si importa.
- **Controller sin cobertura automática**: AGENTS.md solo pide tests de servicio. Tu CLAUDE.md global pide además integración/smoke en proyectos nuevos; lo mínimo sería un smoke test con `WebApplicationFactory` (requiere agregar `Microsoft.AspNetCore.Mvc.Testing` en `Directory.Packages.props` y referencia a API). Lo dejo como paso opcional y no lo hago sin tu OK.
- `warnings as errors`: cuidar nullability y XML docs al agregar miembros.
- Rutas: `GET api/pedidos` y `{id:int}` no colisionan.

## Verificación
1. `dotnet build` (desde `pedidos-web/`) sin warnings.
2. `dotnet test`: los 17 tests nuevos + 2 existentes en verde.
3. `dotnet run --project src/PedidosWeb.API` y probar con curl: ejemplo de la spec (ids 39, 31), sin fechas → 400 `Pedido.FechasRequeridas`, `desde>hasta` → 400 `Pedido.RangoFechasInvalido`.
4. Al cerrar: resumen de archivos modificados y qué cambió en cada uno. Sin commits (los haces tú).
