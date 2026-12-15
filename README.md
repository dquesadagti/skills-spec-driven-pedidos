# Spec-Driven Development con Claude Code

Taller práctico · Unidades 1 y 2 · «Mi primera feature guiada por spec». Estructura estilo [GitHub Skills](https://skills.github.com): cada paso se valida con **GitHub Actions** y Mona te responde en un issue.

## Cómo empezar

Copia el ejercicio a tu cuenta, dale **unos 20 segundos** al bot para preparar el Paso 1 y **actualiza la página**.

[![](https://img.shields.io/badge/Copiar%20ejercicio-%E2%86%92-1f883d?style=for-the-badge&logo=github&labelColor=197935)](https://github.com/new?template_owner=lsandovalgti&template_name=skills-spec-driven-pedidos&owner=%40me&name=skills-spec-driven-pedidos&description=Spec-Driven+Development+con+Claude+Code&visibility=public)

Después, trabaja en la rama `hu-01-listar-pedidos` y haz push: cada push dispara la validación del paso activo en la pestaña **Actions**, y el bot responde en el issue.

<details>
<summary>¿Tienes problemas? 🤷</summary><br/>

Al copiar el ejercicio te recomendamos:

- Como propietario, elige tu cuenta personal.
- Crea un repositorio **público**, porque los privados consumen minutos de Actions.

Si el ejercicio no está listo en 20 segundos, revisa la pestaña [Actions](../../actions):

- Comprueba si hay un trabajo en ejecución. A veces solo tarda un poco más.
- Si aparece un trabajo fallido, avisa al instructor.

</details>

## Los 5 pasos

| Paso | Qué entregas | Qué valida Actions |
|---|---|---|
| 1 | `pedidos-web/AGENTS.md` | ≤40 líneas, 3 reglas SDD, comandos y convenciones reales, sin alucinaciones |
| 2 | `specs/HU-01-listar-pedidos/spec.md` | Sin TODO, ≥5 CA Dado/Cuando/Entonces exactos, ejemplos, errores, fuera de alcance |
| 3 | `specs/HU-01-listar-pedidos/plan.md` | Secciones, un test por cada CA, errores vía `Result` |
| 4 | Código + tests xUnit | `dotnet build/test`, `// CA-xx` por criterio, sin NuGet nuevos, **mutación `<=`→`<`** |
| 5 | Commit `feat: HU-01 ...` | Declara Claude Code + «revisado por mí», secretos, todo en verde |

## Estructura

```text
.github/workflows/   0-start + 1..5 (un workflow por paso, encadenados con gh workflow enable/disable)
.github/steps/       Instrucciones de cada paso (se publican como comentarios del issue)
.github/scripts/     validate.py (validadores) y mutation.sh
material/            Guía PDF y prompt maestro
pedidos-web/         API ASP.NET Core (.NET 10), Clean Architecture, 45 pedidos en memoria
```

No ejecutes `/init`: crea un `CLAUDE.md` y Claude Code dejaría de leer `AGENTS.md`.

&copy; GTI &bull; [MIT License](LICENSE)
