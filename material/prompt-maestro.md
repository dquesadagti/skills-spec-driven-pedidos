# Prompt maestro · Paso 1

Ábrelo en plan mode dentro de `pedidos-web`:

```bash
claude --permission-mode plan
```

Copia y pega el bloque completo.

```text
Actúa como analista técnico de un equipo Scrum. Soy el Product Owner y el desarrollador
de esta historia, y quiero aplicar Spec-Driven Development.

CONTEXTO DEL PROYECTO
- Repositorio: portal web "Pedidos". API REST en ASP.NET Core (.NET 10) con Clean
  Architecture (Domain, Application, Infrastructure, API) y tests xUnit.
- Los datos son de ejemplo y viven en memoria (no hay base de datos).
- El AGENTS.md está vacío a propósito: lo vamos a escribir juntos.
- Historia de usuario del backlog:
  "Como vendedor, quiero listar pedidos filtrando por cliente, estado y rango de fechas."

TU TAREA, EN ESTE ORDEN
1. Explora el repositorio SIN modificar nada: estructura, proyectos, capas, modelos,
   datos de ejemplo, endpoints, manejo de errores y tests existentes. Anota los comandos
   y convenciones que puedas comprobar en los archivos.
2. Hazme una entrevista de máximo 5 preguntas, de a una por vez. Las 2 primeras sobre
   cómo quiero que trabajes en este repo (por ejemplo, qué puedes hacer sin preguntarme).
   El resto, sobre la historia. Pregunta solo lo que el código no responde.
3. Con lo que encontraste y con mis respuestas, genera DOS borradores:
   a) AGENTS.md (máximo 40 líneas, en español), con las secciones que recomienda agents.md:
      - Proyecto: qué es, en 2 líneas.
      - Comandos: compilar, testear y ejecutar la API. Solo los que comprobaste en el repo.
      - Arquitectura y estilo: qué va en cada capa, idioma de los nombres, tipo para el
        dinero, tipo para las fechas, cómo se devuelven los errores (Result, Messages/).
      - Tests: framework, dónde viven, qué se prueba, cómo se nombran y si se usan
        librerías de mocks.
      - Seguridad: nunca secretos ni claves en el código.
      - Reglas de trabajo. Incluye siempre estas tres:
        "toda funcionalidad parte de una spec aprobada en specs/<historia>/spec.md",
        "un test xUnit por criterio de aceptación",
        "no hacer commit sin tests en verde".
        Agrega solo las que salgan de mis respuestas.
   b) specs/HU-01-listar-pedidos/spec.md, con estas secciones:
      - Historia de usuario
      - Objetivo (1 párrafo)
      - Reglas de negocio (RN-01, RN-02...)
      - Criterios de aceptación (CA-01, CA-02... en formato Dado / Cuando / Entonces,
        con los datos de ejemplo del repo)
      - Ejemplos de entrada y salida
      - Errores esperados
      - Fuera de alcance
      - Preguntas abiertas

REGLAS QUE NO PUEDES ROMPER
- NO inventes reglas de negocio ni reglas de trabajo. Si una decisión no salió de mis
  respuestas, escribe "TODO: decidir ..." y explica en una línea por qué importa.
- En AGENTS.md no escribas comandos ni convenciones que no hayas visto en el repo.
- En la spec, deja como TODO, como mínimo: qué pasa con un estado inexistente, qué pasa
  con fechas invertidas, la paginación (tamaño, máximo y orden) y los códigos de error.
- NO escribas código ni tests. NO crees plan.md: eso lo haremos después en plan mode.
- Al final, muéstrame la lista de TODO pendientes de los dos archivos.
```

## Checklist para revisar los borradores

### AGENTS.md

- [ ] Ejecuté cada comando y funciona (`dotnet build`, `dotnet test`, `dotnet run --project src/PedidosWeb.API`).
- [ ] Cada convención existe en el código (búscala). Si no la encuentras, bórrala.
- [ ] Tiene las 3 reglas SDD.
- [ ] Las reglas de trabajo son las que yo respondí, no las que el agente supuso.
- [ ] No hay obviedades: si el agente haría lo mismo sin leer la línea, sobra.

### spec.md

- [ ] Cada TODO está marcado y explica por qué importa.
- [ ] No hay reglas de negocio que yo no haya decidido.
- [ ] Los criterios usan los datos reales de `PedidosEjemplo.cs`.
