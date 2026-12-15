# Pedidos Web

Portal web de pedidos para vendedores. API REST en ASP.NET Core (.NET 10) con Clean Architecture y 45 pedidos de ejemplo en memoria (sin base de datos).

Es el repositorio base del taller **«Mi primera feature guiada por spec»** (Unidades 1 y 2 · Desarrollando con IA).

## Cómo empezar

Requisitos: .NET 10 SDK, Git y Claude Code.

```bash
git init
git add .
git commit -m "chore: base del taller"

dotnet build
dotnet test
dotnet run --project src/PedidosWeb.API
```

Con la API levantada: <http://localhost:5080/api/pedidos/7>

## Estructura

```text
src/
  PedidosWeb.Domain/          Entidades y enums (Pedidos/)
  PedidosWeb.Application/     Servicios, Dtos, Result y mensajes de error
  PedidosWeb.Infrastructure/  Repositorios y datos de ejemplo en memoria
  PedidosWeb.API/             Controllers delgados
tests/
  PedidosWeb.UnitTests/       Tests xUnit de los servicios de Application
specs/                        Una carpeta por historia de usuario
AGENTS.md                     Reglas del proyecto para el agente (vacío: lo escribes en el taller)
```

## Lo que ya existe

- `GET api/pedidos/{id}`: obtiene un pedido. Si no existe responde 404 con `ProblemDetails` y `codigo` = `Pedido.NoEncontrado`.

## Lo que falta (historia del taller)

> «Como vendedor, quiero listar pedidos filtrando por cliente, estado y rango de fechas.»

No ejecutes `/init` en este repositorio: crea un `CLAUDE.md` y Claude Code dejaría de leer `AGENTS.md`.
