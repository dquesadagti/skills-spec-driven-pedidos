## Paso 3: plan.md — del qué al cómo `U2` `U1`

Corregir el plan cuesta minutos; corregir el código, horas. El agente actúa con contexto parcial: **tú cuestionas el plan** antes de aprobarlo.

### :keyboard: Actividad

1. Vuelve a **plan mode** y pide:
   ```text
   Lee @specs/HU-01-listar-pedidos/spec.md y el AGENTS.md.
   Propón un plan para implementarla: enfoque, archivos afectados por capa,
   riesgos y pasos. Incluye un test xUnit por cada criterio de aceptación.
   No escribas código todavía.
   ```
2. Cuestiónalo: ¿inventó reglas? ¿respeta las capas? ¿devuelve `Result.Fail` con `PedidoErrores` y no excepciones? ¿pide al cliente datos que decide el servidor (p. ej. `vendedor`)? ¿agrega NuGet? ¿de dónde salen los 45 pedidos en los tests?
3. Cuando lo apruebes: «Guarda el plan aprobado en `specs/HU-01-listar-pedidos/plan.md`». Commit y push.

### ✅ Qué valida Actions

- `plan.md` con secciones de **Enfoque, Archivos, Riesgos y Pasos**.
- El plan menciona **todos los `CA-xx`** de tu spec (un test por criterio).
- Dice cómo se devuelven los errores (`Result`/`Fail`) y no deja `TODO`.

<details>
<summary>¿No hay feedback? 🤷</summary><br/>

- Haz push a la rama exacta `hu-01-listar-pedidos` (sin prefijos ni sufijos).
- Mona comenta en este issue qué falta. Revisa también la pestaña **Actions** → **Step 3**.
- El validador lee `pedidos-web/...`: comprueba la ruta de cada archivo.
</details>
