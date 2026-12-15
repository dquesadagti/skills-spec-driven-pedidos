## Paso 2: spec.md — el qué lo decides tú `U2` `U1`

La historia del PO: «Como vendedor, quiero listar pedidos filtrando por cliente, estado y rango de fechas.» No dice qué pasa con un estado inexistente, fechas invertidas, paginación ni códigos de error. **Hoy haces de PO y de Dev.**

### :keyboard: Actividad

1. En `pedidos-web/specs/HU-01-listar-pedidos/spec.md` (la crea el prompt maestro) resuelve **cada TODO** con una decisión tuya. Cuatro son obligatorias:
   - **Estados**: ¿texto o número? ¿mayúsculas? ¿estado inexistente?
   - **Fechas**: ¿invertidas = error o vacío? ¿inclusivas? ¿solo una?
   - **Paginación y orden**: tamaño por defecto, máximo, orden, qué más devuelve la respuesta.
   - **Errores**: códigos `Pedido.Xxx` nuevos y su tipo (`Validacion` → 400).
2. Escribe **5 o más criterios** Dado / Cuando / Entonces con datos reales de `PedidosEjemplo.cs` y resultado exacto:
   > **CA-01** Dado los 45 pedidos de ejemplo, cuando filtro por el cliente `C004`, entonces recibo exactamente 5 pedidos: ids 7, 15, 23, 31 y 39.

   Regla de oro: si no sabes cómo escribir el test de un criterio, el criterio no está bien escrito.
3. `git add -A && git commit -m "docs: spec HU-01" && git push`

### ✅ Qué valida Actions

- Secciones: Historia, Objetivo, Reglas de negocio (`RN-xx`), Criterios, Ejemplos, Errores esperados, Fuera de alcance, Preguntas abiertas.
- **Cero `TODO`**.
- ≥ 5 `CA-xx` en una línea con Dado / Cuando / Entonces y un resultado exacto (número, ids o `Fail`).
- ≥ 2 ejemplos de entrada/salida, uno de error HTTP 4xx.
- ≥ 2 códigos nuevos `Pedido.Xxx`; decisiones sobre estado, `desde`/`hasta`, tamaño de página, orden y HTTP 400.
- «Fuera de alcance» con al menos un punto.

<details>
<summary>¿No hay feedback? 🤷</summary><br/>

- Haz push a la rama exacta `hu-01-listar-pedidos` (sin prefijos ni sufijos).
- Mona comenta en este issue qué falta. Revisa también la pestaña **Actions** → **Step 2**.
- El validador lee `pedidos-web/...`: comprueba la ruta de cada archivo.
</details>
