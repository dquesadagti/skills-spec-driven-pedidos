## Paso 5: tú firmas `U1` `U2` (4D)

Si no leíste el diff, no hay commit. Antes, revisa con las 5 preguntas:

1. ¿Cumple la spec, criterio por criterio?
2. ¿Los tests prueban algo real? (haz tú la prueba `<=` → `<`)
3. ¿Hay casos borde sin cubrir? (extremos, página vacía, mayúsculas)
4. ¿Hay secretos en el código?
5. ¿Cambió algo que no pedí? Si no está en la spec, quítalo o agrégalo a la spec primero.

### :keyboard: Actividad

Haz el commit final con **este formato** y push:

```text
feat: HU-01 listar pedidos con filtros

Spec, plan y tests por criterio (CA-01..CA-xx).
Código generado con Claude Code y revisado por mí.
```

### ✅ Qué valida Actions

- Commit `feat: HU-01 ...` que declara el uso de IA (Claude Code) y que lo **revisaste por mí** (Diligencia 4D).
- Compila, tests en verde y prueba de mutación superada.
- `AGENTS.md`, `spec.md` y `plan.md` siguen cumpliendo los pasos 1–3.
- Sin secretos en el código.

<details>
<summary>¿No hay feedback? 🤷</summary><br/>

- Haz push a la rama exacta `hu-01-listar-pedidos` (sin prefijos ni sufijos).
- Mona comenta en este issue qué falta. Revisa también la pestaña **Actions** → **Step 5**.
- El validador lee `pedidos-web/...`: comprueba la ruta de cada archivo.
</details>
