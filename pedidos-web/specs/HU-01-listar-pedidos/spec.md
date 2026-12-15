# HU-01 · Listar pedidos

## Historia de usuario
Como vendedor, quiero listar pedidos filtrando por cliente, estado y rango de fechas.

## Objetivo
Permitir que el vendedor consulte los pedidos registrados acotándolos por nombre de cliente (coincidencia parcial), por estado y por un rango de fechas obligatorio, para ubicar rápidamente los pedidos que le interesan. El resultado se entrega paginado y ordenado del más reciente al más antiguo. Los datos provienen de los 45 pedidos de ejemplo en memoria.

## Reglas de negocio
- RN-01: El filtro `cliente` es opcional y busca por coincidencia parcial en `NombreCliente`, ignorando mayúsculas y minúsculas pero distinguiendo tildes (`libreria` no encuentra «Librería»).
- RN-02: El filtro `estado` es opcional, se recibe como texto sin distinguir mayúsculas y corresponde a un valor de `EnumEstadoPedido` (Pendiente, Confirmado, Despachado, Cancelado). Un valor que no corresponde a ningún estado es un error de validación.
- RN-03: `desde` y `hasta` son obligatorios en toda consulta y filtran por `Pedido.Fecha`. Ambos límites son inclusivos. Si falta alguno, o si `desde` > `hasta`, la consulta es un error de validación.
- RN-04: Los filtros presentes se combinan con AND (el pedido debe cumplirlos todos).
- RN-05: Si ningún pedido cumple los filtros, la respuesta es exitosa con una lista vacía (no es error).
- RN-06: Orden fijo: `Fecha` descendente y, ante igual fecha, `Id` descendente.
- RN-07: Paginación con `pagina` (empieza en 1; por defecto 1) y `tamanoPagina`. Tamaño por defecto: 10; máximo: 50. Un `tamanoPagina` menor que 1 o mayor que 50, o una `pagina` menor que 1, es un error de validación. Una `pagina` mayor al total de páginas no es error: devuelve lista vacía.
- RN-08: La respuesta es una lista simple de `PedidoDto` existente (id, código y nombre de cliente, código de vendedor, fecha, estado, total), sin total de registros ni de páginas.
- RN-09: El vendedor ve todos los pedidos (no se limita por `CodigoVendedor`).

## Criterios de aceptación
Ruta: `GET api/pedidos?cliente&estado&desde&hasta&pagina&tamanoPagina`.

- CA-01: Dado los 45 pedidos de ejemplo, cuando consulto con `cliente=Monteverde`, `desde=2026-09-01` y `hasta=2026-11-30`, entonces recibo exactamente 5 pedidos: ids 39, 31, 23, 15 y 7, en ese orden.
- CA-02: Dado los 45 pedidos de ejemplo, cuando consulto con `estado=Cancelado`, `desde=2026-09-01` y `hasta=2026-11-30`, entonces recibo exactamente 5 pedidos: ids 41, 32, 23, 14 y 5, en ese orden.
- CA-03: Dado los 45 pedidos de ejemplo, cuando consulto con `estado=cancelado` (minúsculas), `desde=2026-09-01` y `hasta=2026-11-30`, entonces recibo los mismos 5 pedidos que en CA-02: ids 41, 32, 23, 14 y 5.
- CA-04: Dado los 45 pedidos de ejemplo, cuando consulto con `desde=2026-10-02` y `hasta=2026-10-10`, entonces recibo exactamente 4 pedidos: ids 20, 19, 18 y 17, en ese orden.
- CA-05: Dado los 45 pedidos de ejemplo, cuando consulto con `desde=2026-10-31` y `hasta=2026-10-31`, entonces recibo exactamente 1 pedido: id 31 (límites inclusivos).
- CA-06: Dado los 45 pedidos de ejemplo, cuando consulto con `cliente=Monteverde`, `estado=Despachado`, `desde=2026-09-01` y `hasta=2026-11-30`, entonces recibo exactamente 2 pedidos: ids 39 y 31, en ese orden.
- CA-07: Dado los 45 pedidos de ejemplo, cuando consulto con `cliente=monteverde` (minúsculas), `desde=2026-09-01` y `hasta=2026-11-30`, entonces recibo los mismos 5 pedidos que en CA-01.
- CA-08: Dado los 45 pedidos de ejemplo, cuando consulto con `cliente=libreria` (sin tilde), `desde=2026-09-01` y `hasta=2026-11-30`, entonces recibo 0 pedidos; y con `cliente=librería` recibo exactamente 5 pedidos: ids 40, 32, 24, 16 y 8.
- CA-09: Dado los 45 pedidos de ejemplo, cuando consulto con `cliente=NoExiste`, `desde=2026-09-01` y `hasta=2026-11-30`, entonces recibo 0 pedidos con resultado exitoso.
- CA-10: Dado los 45 pedidos de ejemplo, cuando consulto con `desde=2026-09-01` y `hasta=2026-11-30` sin paginación, entonces recibo exactamente 10 pedidos: ids 45 al 36, en ese orden.
- CA-11: Dado los 45 pedidos de ejemplo, cuando consulto con `desde=2026-09-01`, `hasta=2026-11-30`, `pagina=5` y `tamanoPagina=10`, entonces recibo exactamente 5 pedidos: ids 5, 4, 3, 2 y 1, en ese orden.
- CA-12: Dado los 45 pedidos de ejemplo, cuando consulto con `cliente=Monteverde` y sin `desde` ni `hasta`, entonces el resultado es `Fail` con código `Pedido.FechasRequeridas`.
- CA-13: Dado los 45 pedidos de ejemplo, cuando consulto con `desde=2026-10-02` y sin `hasta`, entonces el resultado es `Fail` con código `Pedido.FechasRequeridas`.
- CA-14: Dado los 45 pedidos de ejemplo, cuando consulto con `desde=2026-11-30` y `hasta=2026-09-01`, entonces el resultado es `Fail` con código `Pedido.RangoFechasInvalido`.
- CA-15: Dado los 45 pedidos de ejemplo, cuando consulto con `estado=Foo`, `desde=2026-09-01` y `hasta=2026-11-30`, entonces el resultado es `Fail` con código `Pedido.EstadoInvalido`.
- CA-16: Dado los 45 pedidos de ejemplo, cuando consulto con `desde=2026-09-01`, `hasta=2026-11-30` y `tamanoPagina=51`, entonces el resultado es `Fail` con código `Pedido.PaginacionInvalida`; lo mismo con `tamanoPagina=0` o `pagina=0`.
- CA-17: Dado los 45 pedidos de ejemplo, cuando consulto con `desde=2026-09-01`, `hasta=2026-11-30`, `pagina=6` y `tamanoPagina=10`, entonces recibo 0 pedidos con resultado exitoso.

## Ejemplos de entrada y salida
### Ejemplo 1: consulta exitosa (200)
Entrada:
```http
GET /api/pedidos?cliente=Monteverde&estado=Despachado&desde=2026-09-01&hasta=2026-11-30
```
Salida (lista simple, orden fecha descendente):
```json
HTTP/1.1 200 OK

[
  {
    "id": 39,
    "codigoCliente": "C004",
    "nombreCliente": "Distribuidora Monteverde",
    "codigoVendedor": "V01",
    "fecha": "2026-11-16",
    "estado": "Despachado",
    "total": 23421.90
  },
  {
    "id": 31,
    "codigoCliente": "C004",
    "nombreCliente": "Distribuidora Monteverde",
    "codigoVendedor": "V02",
    "fecha": "2026-10-31",
    "estado": "Despachado",
    "total": 206309.50
  }
]
```

### Ejemplo 2: faltan las fechas (400)
Entrada:
```http
GET /api/pedidos?cliente=Monteverde
```
Salida (`ProblemDetails` con la extensión `codigo`):
```json
HTTP/1.1 400 Bad Request

{
  "title": "Debe indicar las fechas desde y hasta.",
  "status": 400,
  "codigo": "Pedido.FechasRequeridas"
}
```

### Ejemplo 3: rango de fechas invertido (400)
Entrada:
```http
GET /api/pedidos?desde=2026-11-30&hasta=2026-09-01
```
Salida:
```json
HTTP/1.1 400 Bad Request

{
  "title": "La fecha desde no puede ser posterior a la fecha hasta.",
  "status": 400,
  "codigo": "Pedido.RangoFechasInvalido"
}
```

## Errores esperados
Todos de tipo `Validacion` (`ResultadoHttpHelper` los traduce a HTTP 400 con `ProblemDetails` y extensión `codigo`). Se definen en `Application/Messages/`.

| Código | Cuándo | Mensaje |
|---|---|---|
| `Pedido.FechasRequeridas` | Falta `desde` o `hasta` | Debe indicar las fechas desde y hasta. |
| `Pedido.RangoFechasInvalido` | `desde` es posterior a `hasta` | La fecha desde no puede ser posterior a la fecha hasta. |
| `Pedido.EstadoInvalido` | `estado` no corresponde a un `EnumEstadoPedido` | El estado indicado no es válido. |
| `Pedido.PaginacionInvalida` | `pagina` < 1, o `tamanoPagina` < 1 o > 50 | La página debe ser 1 o mayor y el tamaño de página debe estar entre 1 y 50. |

## Fuera de alcance
- Autenticación y limitar pedidos por vendedor.
- Búsqueda por código de cliente.
- Filtros por monto o por vendedor.
- Exportación del listado.
- Base de datos real (los datos siguen en memoria).

## Preguntas abiertas
- Ninguna pendiente.
