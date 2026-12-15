## Paso 1: AGENTS.md — contexto deliberado `U1` `U2`

_Lo que no escribes, el agente lo supone._ Este paso: que el agente **descubra** las convenciones reales del repo y tú **verifiques** cada línea.

### :keyboard: Actividad

1. Clona tu repo y crea la rama de trabajo (el nombre se valida):
   ```bash
   git checkout -b hu-01-listar-pedidos
   ```
2. Entra a `pedidos-web/`, comprueba que compila y abre Claude Code **en plan mode**:
   ```bash
   cd pedidos-web && dotnet build && dotnet test
   claude --permission-mode plan
   ```
3. Pega el prompt de [`material/prompt-maestro.md`](../../material/prompt-maestro.md), responde sus preguntas (cortas) y pide en modo manual: «Escribe los dos archivos». **No ejecutes `/init`**: crea un `CLAUDE.md` y Claude dejaría de leer `AGENTS.md`.
4. Caza la alucinación `U1`: por cada línea de `AGENTS.md` pregúntate «¿lo vi en el repo?». Ejecuta cada comando. Borra lo que sea hipótesis del modelo.
5. Haz commit y push de `pedidos-web/AGENTS.md`:
   ```bash
   git add -A && git commit -m "docs: AGENTS.md revisado" && git push -u origin hu-01-listar-pedidos
   ```

### ✅ Qué valida Actions

- `AGENTS.md` no vacío, **≤ 40 líneas**, sin `TODO`.
- Secciones: Proyecto, Comandos, Arquitectura, Tests, Seguridad, Reglas de trabajo.
- Las **3 reglas SDD** (spec aprobada en `specs/<historia>/spec.md`, un test xUnit por criterio, no commit sin tests en verde).
- Comandos `dotnet build/test/run` y convenciones reales: `Result`, `Messages/`, `DateOnly`, `decimal`.
- Sin paquetes o tecnologías que el repo no usa (Moq, FluentValidation, Entity Framework…) y sin `CLAUDE.md`.

<details>
<summary>¿No hay feedback? 🤷</summary><br/>

- Haz push a la rama exacta `hu-01-listar-pedidos` (sin prefijos ni sufijos).
- Mona comenta en este issue qué falta. Revisa también la pestaña **Actions** → **Step 1**.
- El validador lee `pedidos-web/...`: comprueba la ruta de cada archivo.
</details>
