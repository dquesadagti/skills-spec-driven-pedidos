## Paso 4: implementa con tests `U1` `U2`

Una corrida no prueba nada: lo que fija el comportamiento son **criterios y tests**. Cambia a **accept edits** y pide:

```text
Implementa el plan aprobado de @specs/HU-01-listar-pedidos/plan.md de a un paso.
Para cada criterio de aceptación escribe su test xUnit con el ID del criterio en un
comentario (// CA-01). Prueba la lógica en el servicio de PedidosWeb.Application;
el controller solo traduce el Result a HTTP. Ejecuta dotnet test al terminar cada
paso y muéstrame el resultado.
```

### :keyboard: Actividad

1. Implementa y revisa cada paso. Nombres de test: `Metodo_Escenario_Resultado`; compara con `PedidoErrores.Xxx.Codigo`, nunca con texto literal.
2. Arma tu tabla de trazabilidad CA → test → estado.
3. Commit y push (`dotnet build` y `dotnet test` deben pasar localmente).

### ✅ Qué valida Actions

- `dotnet build` y `dotnet test` en verde (.NET 10).
- Cada `CA-xx` de la spec tiene un test con el comentario `// CA-xx`.
- Los códigos `Pedido.Xxx` de la spec existen en `PedidoErrores.cs`; tests sin códigos literales; nombres `Metodo_Escenario_Resultado`.
- El controller expone el `[HttpGet]` del listado; **sin paquetes NuGet nuevos**.
- **Prueba de mutación automática**: Actions cambia `<=` por `<` (y `>=` por `>`) en `Application/Services`. Si tus tests siguen en verde, tus asserts son débiles (no cubren los extremos del rango).

<details>
<summary>¿No hay feedback? 🤷</summary><br/>

- Haz push a la rama exacta `hu-01-listar-pedidos` (sin prefijos ni sufijos).
- Mona comenta en este issue qué falta. Revisa también la pestaña **Actions** → **Step 4**.
- El validador lee `pedidos-web/...`: comprueba la ruta de cada archivo.
</details>
