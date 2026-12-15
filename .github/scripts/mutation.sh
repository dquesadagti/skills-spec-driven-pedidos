#!/usr/bin/env bash
# Prueba de 2 minutos del Paso 5, automatizada: cambia <= por < (y >= por >) en
# Application/Services. Si los tests siguen en verde, los asserts son débiles.
set -uo pipefail
cd "${1:-pedidos-web}"
mapfile -t files < <(grep -rlE '<=|>=' src/PedidosWeb.Application/Services --include=*.cs || true)
if [ ${#files[@]} -eq 0 ]; then
  echo "- ⚠️ No hay comparaciones \`<=\`/\`>=\` en Application/Services: no se pudo aplicar la prueba de mutación (¿comparas fechas con otra forma? revísalo a mano)."
  exit 0
fi
for f in "${files[@]}"; do
  sed -i -E 's/<=/</g; s/>=/>/g' "$f"
done
if dotnet test --nologo -v q >/tmp/mut.log 2>&1; then
  echo "- ❌ Tests en verde con \`<=\`→\`<\` y \`>=\`→\`>\` en: ${files[*]}. Tus asserts no cubren los extremos del rango (U1: tests que confirman su propio error)."
  git checkout -- . 2>/dev/null || true
  exit 1
fi
echo "- ✅ Prueba de mutación superada: los tests detectan el cambio de \`<=\` a \`<\`."
git checkout -- . 2>/dev/null || true
exit 0
