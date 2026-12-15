#!/usr/bin/env python3
"""Validadores del taller. Uso: validate.py <stepN> [--root RAIZ_REPO]

Cada validador imprime los hallazgos como lista Markdown y sale con 1 si hay
errores. Nada de esto depende de la solución del alumno: solo comprueba que
cada artefacto (AGENTS.md, spec, plan, tests, commit) cumpla lo que pide la guía.
"""
import argparse
import re
import subprocess
import sys
from pathlib import Path

HU = "HU-01-listar-pedidos"
SECCIONES_SPEC = [
    "Historia de usuario", "Objetivo", "Reglas de negocio",
    "Criterios de aceptación", "Ejemplos de entrada y salida",
    "Errores esperados", "Fuera de alcance", "Preguntas abiertas",
]
SECCIONES_AGENTS = ["proyecto", "comandos", "arquitectura", "tests", "seguridad", "reglas de trabajo"]
SECCIONES_PLAN = ["enfoque", "archivos", "riesgos", "pasos"]
# Paquetes/convenciones que el repo NO usa: si aparecen en AGENTS.md son alucinación (U1).
INEXISTENTES = ["Moq", "NSubstitute", "FluentValidation", "AutoMapper", "MediatR",
                "Entity Framework", "EntityFramework", "Dapper", "Serilog", "SQL Server", "Swagger"]


class Reporte:
    def __init__(self):
        self.errores, self.avisos = [], []

    def error(self, msg):
        self.errores.append(msg)

    def aviso(self, msg):
        self.avisos.append(msg)

    def cerrar(self, titulo):
        if self.errores:
            print(f"### ❌ {titulo}: faltan {len(self.errores)} cosa(s)\n")
            for e in self.errores:
                print(f"- {e}")
        else:
            print(f"### ✅ {titulo}: todo en orden")
        for a in self.avisos:
            print(f"- ⚠️ {a}")
        return 1 if self.errores else 0


def leer(p: Path) -> str:
    return p.read_text(encoding="utf-8") if p.is_file() else ""


def titulos(texto: str):
    return [l.lstrip("#").strip().lower() for l in texto.splitlines() if l.lstrip().startswith("#")]


def tiene_seccion(texto: str, nombre: str) -> bool:
    n = nombre.lower()
    return any(n in t for t in titulos(texto))


def seccion(texto: str, nombre: str) -> str:
    """Cuerpo de la sección cuyo título contiene `nombre` (hasta el siguiente título)."""
    out, dentro = [], False
    for l in texto.splitlines():
        if l.lstrip().startswith("#"):
            dentro = nombre.lower() in l.lower()
            continue
        if dentro:
            out.append(l)
    return "\n".join(out)


def criterios(spec: str):
    """Devuelve {CA-xx: texto de la línea}."""
    res = {}
    for l in spec.splitlines():
        m = re.search(r"\bCA-(\d{2,})\b", l)
        if m and re.search(r"\bDado\b", l, re.I):
            res.setdefault(f"CA-{m.group(1)}", l)
    return res


def rutas(root: Path):
    return (root / "pedidos-web", root / "pedidos-web" / "specs" / HU)


# ───────────── Paso 1 · AGENTS.md ─────────────
def step1(root: Path) -> int:
    r, (base, _) = Reporte(), rutas(root)
    texto = leer(base / "AGENTS.md")
    if not texto.strip():
        r.error("`pedidos-web/AGENTS.md` está vacío. Escríbelo con el prompt maestro (Paso 1).")
        return r.cerrar("Paso 1 · AGENTS.md")
    lineas = [l for l in texto.splitlines()]
    while lineas and not lineas[-1].strip():
        lineas.pop()
    if len(lineas) > 40:
        r.error(f"AGENTS.md tiene {len(lineas)} líneas; el máximo es 40. Borra lo que el agente haría igual sin leerlo.")
    if re.search(r"\bTODO\b", texto):
        r.error("Quedan `TODO` en AGENTS.md: resuélvelos o bórralos.")
    for s in SECCIONES_AGENTS:
        if not tiene_seccion(texto, s):
            r.error(f"Falta la sección **{s.capitalize()}** (como título `#`/`##`).")
    bajo = texto.lower()
    if not re.search(r"specs/[^\s`]*spec\.md", bajo):
        r.error("Falta la regla SDD: «toda funcionalidad parte de una spec aprobada en `specs/<historia>/spec.md`».")
    if not re.search(r"un test xunit por criterio", bajo):
        r.error("Falta la regla SDD: «un test xUnit por criterio de aceptación».")
    if not re.search(r"commit sin tests en verde", bajo):
        r.error("Falta la regla SDD: «no hacer commit sin tests en verde».")
    for cmd in ("dotnet build", "dotnet test", "dotnet run"):
        if cmd not in bajo:
            r.error(f"Falta el comando `{cmd}` (solo los que comprobaste en el repo).")
    for k in ("DateOnly", "decimal", "Result"):
        if k.lower() not in bajo:
            r.error(f"Falta la convención real del repo: `{k}` (fechas=DateOnly, dinero=decimal, errores=Result).")
    if "messages" not in bajo:
        r.error("Falta mencionar `Messages/` (errores centralizados en `PedidoErrores`).")
    positivas = "\n".join(l for l in bajo.splitlines() if not re.search(r"\b(no|sin|nunca|evitar)\b", l))
    for x in INEXISTENTES:
        if x.lower() in positivas:
            r.error(f"Mencionas `{x}`, que NO existe en este repo: es una alucinación (U1). Bórralo.")
    if list(root.rglob("CLAUDE.md")):
        r.error("Existe un `CLAUDE.md`: seguramente ejecutaste `/init`. Bórralo; Claude dejaría de leer AGENTS.md.")
    return r.cerrar("Paso 1 · AGENTS.md")


# ───────────── Paso 2 · spec.md ─────────────
def step2(root: Path) -> int:
    r, (_, specdir) = Reporte(), rutas(root)
    spec = leer(specdir / "spec.md")
    if not spec.strip():
        r.error(f"Falta `pedidos-web/specs/{HU}/spec.md`.")
        return r.cerrar("Paso 2 · spec.md")
    for s in SECCIONES_SPEC:
        if not tiene_seccion(spec, s):
            r.error(f"Falta la sección **{s}**.")
    if re.search(r"\bTODO\b", spec):
        r.error("Quedan `TODO` en la spec: cada uno es una decisión tuya pendiente.")
    cas = criterios(spec)
    if len(cas) < 5:
        r.error(f"Solo {len(cas)} criterios de aceptación válidos (CA-xx con Dado/Cuando/Entonces); se piden 5 o más.")
    for ca, l in cas.items():
        if not (re.search(r"\bCuando\b", l, re.I) and re.search(r"\bEntonces\b", l, re.I)):
            r.error(f"{ca}: usa el formato **Dado / Cuando / Entonces** en una sola línea.")
            continue
        entonces = re.split(r"\bEntonces\b", l, flags=re.I)[-1]
        if not re.search(r"\d|\bFail\b|vac[ií]o", entonces):
            r.error(f"{ca}: el «Entonces» no tiene un resultado exacto (cantidad, ids, error). Si no puedes escribir su test, no está bien escrito.")
    if not re.search(r"\bRN-\d{2,}\b", spec):
        r.error("No hay reglas de negocio con ID (RN-01, RN-02...).")
    bloques = re.findall(r"```.*?```", spec, re.S)
    if len(bloques) < 2:
        r.error("Se piden 2 o más ejemplos de entrada y salida (bloques de código).")
    if not any(re.search(r"\b4\d\d\b", b) for b in bloques):
        r.error("Ninguno de los ejemplos muestra un error (HTTP 4xx).")
    codigos = {c for c in re.findall(r"Pedido\.[A-Za-z]+", spec) if c != "Pedido.NoEncontrado"}
    if len(codigos) < 2:
        r.error("Define al menos 2 códigos de error nuevos `Pedido.Xxx` (estado inválido, fechas invertidas, paginación...).")
    t = spec.lower()
    for k, msg in [("estado", "estados"), ("desde", "fecha desde"), ("hasta", "fecha hasta"),
                   (r"tama[nñ]o", "tamaño de página"), ("orden", "orden"), ("400", "HTTP 400")]:
        if not re.search(k, t):
            r.error(f"La spec no decide sobre **{msg}** (obligatorio en el Paso 2).")
    if not re.search(r"^\s*[-*]\s+\S", seccion(spec, "Fuera de alcance"), re.M):
        r.error("«Fuera de alcance» está vacío: di qué NO se construye (¿filtro por vendedor?).")
    if not re.search(r"PedidosEjemplo|45 pedidos", spec):
        r.aviso("Los criterios deberían partir de los 45 pedidos de `PedidosEjemplo.cs`.")
    return r.cerrar("Paso 2 · spec.md")


# ───────────── Paso 3 · plan.md ─────────────
def step3(root: Path) -> int:
    r, (_, specdir) = Reporte(), rutas(root)
    plan, spec = leer(specdir / "plan.md"), leer(specdir / "spec.md")
    if not plan.strip():
        r.error(f"Falta `pedidos-web/specs/{HU}/plan.md` (guárdalo tras aprobarlo en plan mode).")
        return r.cerrar("Paso 3 · plan.md")
    for s in SECCIONES_PLAN:
        if not tiene_seccion(plan, s):
            r.error(f"El plan no tiene una sección de **{s}**.")
    faltan = [ca for ca in criterios(spec) if ca not in plan]
    if faltan:
        r.error("El plan no incluye un test para: " + ", ".join(faltan) + ".")
    for capa in ("Domain", "Application", "Infrastructure", "API"):
        if capa not in plan:
            r.aviso(f"El plan no menciona la capa `{capa}` (¿no la toca? dilo expresamente).")
    if re.search(r"\bTODO\b", plan):
        r.error("Quedan `TODO` en el plan.")
    if not re.search(r"Result|Fail", plan):
        r.error("El plan no dice cómo se devuelven los errores (`Result.Fail` + `PedidoErrores`).")
    return r.cerrar("Paso 3 · plan.md")


# ───────────── Paso 4 · tests y trazabilidad (dotnet lo corre el workflow) ─────────────
def git(root: Path, *a) -> str:
    p = subprocess.run(["git", "-C", str(root), *a], capture_output=True, text=True)
    return p.stdout


def step4(root: Path, base_ref: str = "origin/main") -> int:
    r, (base, specdir) = Reporte(), rutas(root)
    spec = leer(specdir / "spec.md")
    tests = "\n".join(leer(p) for p in (base / "tests").rglob("*.cs"))
    for ca in criterios(spec):
        if not re.search(rf"//\s*{ca}\b", tests):
            r.error(f"Ningún test lleva el comentario `// {ca}`: un test xUnit por criterio.")
    errores_cs = leer(base / "src/PedidosWeb.Application/Messages/PedidoErrores.cs")
    for c in sorted({c for c in re.findall(r"Pedido\.[A-Za-z]+", spec)}):
        if c not in errores_cs:
            r.error(f"El código `{c}` de la spec no está en `PedidoErrores.cs` (errores centralizados).")
    if re.search(r'"Pedido\.[A-Za-z]+"', tests):
        r.error("Un test compara el código de error con texto literal; usa la constante `PedidoErrores.Xxx.Codigo`.")
    for m in re.finditer(r"\b(?:Task|void)\s+(\w+)\s*\(", tests):
        if m.group(1).count("_") < 2 and not m.group(1).startswith("Dispose"):
            r.error(f"El test `{m.group(1)}` no sigue `Metodo_Escenario_Resultado`.")
    ctrl = leer(base / "src/PedidosWeb.API/Pedidos/PedidosController.cs")
    if len(re.findall(r"\[HttpGet", ctrl)) < 2:
        r.error("El controller no expone el endpoint de listado (`[HttpGet]` en `PedidosController`).")
    diff = git(root, "diff", f"{base_ref}...HEAD", "--", "pedidos-web/Directory.Packages.props", "pedidos-web/**/*.csproj")
    if re.search(r"^\+.*(PackageVersion|PackageReference)", diff, re.M):
        r.error("Agregaste paquetes NuGet. Nadie lo decidió: quítalos o agrégalos primero a la spec y a AGENTS.md.")
    return r.cerrar("Paso 4 · código y tests (trazabilidad)")


# ───────────── Paso 5 · commit firmado ─────────────
SECRETOS = re.compile(r"(?i)(api[_-]?key|secret|password|passwd|token|connectionstring)\s*[\"']?\s*[:=]\s*[\"'][^\"']{6,}[\"']|AKIA[0-9A-Z]{16}|ghp_[A-Za-z0-9]{30,}")


def step5(root: Path) -> int:
    r, (base, _) = Reporte(), rutas(root)
    msg = git(root, "log", "-1", "--format=%B").strip()
    primera = msg.splitlines()[0] if msg else ""
    if not re.match(r"^feat:\s*HU-01\b", primera):
        r.error(f"El mensaje de commit debe empezar con `feat: HU-01 ...` (es: «{primera}»).")
    if "claude code" not in msg.lower():
        r.error("El commit no declara el uso de IA (4D · Diligencia): «Código generado con Claude Code y revisado por mí.»")
    if "revisado por mí" not in msg.lower() and "revisado por mi" not in msg.lower():
        r.error("El commit no dice que revisaste el código («...revisado por mí»).")
    if not re.search(r"CA-01", msg) and "CA-" not in msg:
        r.aviso("El commit podría citar el rango de criterios (CA-01..CA-xx).")
    for p in list((base / "src").rglob("*")) + list((base / "tests").rglob("*")) + list(base.glob("appsettings*.json")):
        if p.is_file() and p.suffix in {".cs", ".json", ".csproj", ".props"} and "/obj/" not in str(p) and "/bin/" not in str(p):
            if SECRETOS.search(leer(p)):
                r.error(f"Posible secreto en `{p.relative_to(root)}`.")
    for f, fn in ((1, step1), (2, step2), (3, step3)):
        import io, contextlib
        buf = io.StringIO()
        with contextlib.redirect_stdout(buf):
            code = fn(root)
        if code:
            r.error(f"Los artefactos del Paso {f} ya no cumplen (corre ese validador): " + buf.getvalue().splitlines()[0])
    return r.cerrar("Paso 5 · entrega")


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("step", choices=["step1", "step2", "step3", "step4", "step5"])
    ap.add_argument("--root", default=".")
    ap.add_argument("--base-ref", default="origin/main")
    a = ap.parse_args()
    root = Path(a.root).resolve()
    fn = {"step1": step1, "step2": step2, "step3": step3, "step5": step5}.get(a.step)
    return step4(root, a.base_ref) if a.step == "step4" else fn(root)


if __name__ == "__main__":
    sys.exit(main())
