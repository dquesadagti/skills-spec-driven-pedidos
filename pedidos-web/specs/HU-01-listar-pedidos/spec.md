# HU-01 · Listar pedidos

## Historia de usuario
Como vendedor, quiero listar pedidos filtrando por cliente, estado y rango de fechas.

## Objetivo
Permitir que el vendedor consulte los pedidos registrados acotándolos por nombre de cliente (coincidencia parcial), por estado y por un rango de fechas obligatorio, para ubicar rápidamente los pedidos que le interesan. Los datos provienen de los 45 pedidos de ejemplo en memoria.

## Reglas de negocio
- RN-01: El filtro de cliente es opcional y busca por coincidencia parcial en `NombreCliente`.
  - TODO: decidir si ignora mayúsculas/minúsculas y tildes («libreria» vs «Librería»). Importa porque cambia qué pedidos devuelve la misma consulta.
- RN-02: El filtro de estado es opcional y usa los estados de `EnumEstadoPedido` (Pendiente, Confirmado, Despachado, Cancelado).
  - TODO: decidir el formato del valor (texto o número, mayúsculas) y qué pasa con un estado inexistente (¿400 o lista vacía?). Importa porque define el contrato y evita que un error tipográfico parezca «sin pedidos».
- RN-03: `desde` y `hasta` son obligatorios en toda consulta y filtran por `Pedido.Fecha`. Si falta alguna, la consulta es inválida (error de validación).
  - TODO: decidir si los límites son inclusivos o exclusivos. Importa porque un pedido del día exacto del límite entra o no.
  - TODO: decidir qué pasa con fechas invertidas (`desde` > `hasta`): ¿error de validación o lista vacía? Importa porque un rango vacío por error de captura se confunde con «sin resultados».
- RN-04: Los filtros presentes se combinan entre sí (todos deben cumplirse).
  - TODO: confirmar que la combinación es AND. Importa porque OR devolvería muchos más pedidos.
- RN-05: Cada pedido del listado usa el formato `PedidoDto` existente (id, código y nombre de cliente, código de vendedor, fecha, estado, total).
  - TODO: decidir paginación: tamaño por defecto, tamaño máximo y orden (¿por fecha o por id?, ¿asc o desc?). Importa porque sin orden estable las páginas se repiten o se saltan pedidos.
  - TODO: decidir la forma de la respuesta (lista simple o con total de registros y página). Importa porque cambia el contrato que consume el portal.

## Criterios de aceptación
Nombres de parámetros provisionales: `cliente`, `estado`, `desde`, `hasta`.
TODO: decidir nombres definitivos y ruta. Importa porque son el contrato público de la API.

- CA-01: Dado los 45 pedidos de ejemplo, cuando consulto con `cliente=Monteverde`, `desde=2026-09-01` y `hasta=2026-11-30`, entonces recibo exactamente 5 pedidos: ids 7, 15, 23, 31 y 39.
- CA-02: Dado los 45 pedidos de ejemplo, cuando consulto con `estado=Cancelado`, `desde=2026-09-01` y `hasta=2026-11-30`, entonces recibo exactamente 5 pedidos: ids 5, 14, 23, 32 y 41. (Depende del TODO de formato de estado.)
- CA-03: Dado los 45 pedidos de ejemplo, cuando consulto con `desde=2026-10-02` y `hasta=2026-10-10`, entonces recibo exactamente 4 pedidos: ids 17, 18, 19 y 20. (Fechas elegidas sin pedidos en los límites, para no depender del TODO de inclusividad.)
- CA-04: Dado los 45 pedidos de ejemplo, cuando consulto con `cliente=Monteverde`, `estado=Despachado`, `desde=2026-09-01` y `hasta=2026-11-30`, entonces recibo exactamente 2 pedidos: ids 31 y 39.
- CA-05: Dado los 45 pedidos de ejemplo, cuando consulto con `cliente=Monteverde` y sin `desde` ni `hasta`, entonces el resultado es `Fail` de tipo `Validacion` y no se devuelve ningún pedido.
- CA-06: Dado los 45 pedidos de ejemplo, cuando consulto con `desde=2026-10-02` y sin `hasta`, entonces el resultado es `Fail` de tipo `Validacion`.
- CA-07: Dado los 45 pedidos de ejemplo, cuando consulto con `cliente=NoExiste`, `desde=2026-09-01` y `hasta=2026-11-30`, entonces recibo 0 pedidos.
  - TODO: confirmar que «sin coincidencias» es lista vacía y no error. Importa porque el portal debe mostrar «sin resultados» y no una falla.
- Pendientes de criterio hasta resolver los TODO: estado inexistente, fechas invertidas y paginación.

## Ejemplos de entrada y salida
- Entrada (ruta propuesta): `GET /api/pedidos?cliente=Monteverde&estado=Despachado&desde=2026-09-01&hasta=2026-11-30`
  Salida 200: pedido 31 (C004, V02, 2026-10-31, Despachado, 206309.50) y pedido 39 (C004, V01, 2026-11-16, Despachado, 23421.90).
  TODO: decidir la forma final de la salida (ver RN-05).
- Entrada: `GET /api/pedidos?cliente=Monteverde` (sin fechas)
  Salida 400 `ProblemDetails` con `codigo` = TODO (código del error de fechas faltantes).

## Errores esperados
- Fechas faltantes (`desde` o `hasta`): tipo `Validacion` (`ResultadoHttpHelper` ya lo traduce a HTTP 400).
  - TODO: decidir el código `Pedido.Xxx` y el mensaje. Importa porque el cliente interpreta el código estable.
- Estado inexistente: TODO: decidir código, tipo y HTTP. Importa porque define si el vendedor ve un error o una lista vacía.
- Fechas invertidas: TODO: decidir código, tipo y HTTP. Importa por la misma razón.
- Paginación inválida (tamaño 0, negativo o mayor al máximo): TODO: decidir si es error o se ajusta. Importa porque evita respuestas enormes o ambiguas.

## Fuera de alcance
- TODO: confirmar con el PO. Candidatos sugeridos, no decididos: restringir los pedidos al vendedor autenticado (hoy no hay autenticación), búsqueda por código de cliente, filtros por monto o vendedor, exportación, edición de pedidos, base de datos real. Importa para no ampliar el alcance sin querer.

## Preguntas abiertas
- Pendientes ya marcados arriba: mayúsculas/tildes en nombre, formato de estado, estado inexistente, límites de fecha, fechas invertidas, AND entre filtros, paginación (tamaño, máximo, orden), forma de respuesta, nombres de parámetros y ruta, códigos de error, fuera de alcance.
- TODO: decidir si «como vendedor» implica ver solo sus pedidos (`CodigoVendedor`). Importa porque sin autenticación no hay forma de saber quién consulta.
