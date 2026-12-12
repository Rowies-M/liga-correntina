# .NET: resultados y partidos

**Pedido:** "Quiero cargar resultados y consultar los partidos de un equipo."

## Los 2 endpoints

| Endpoint | Para qué |
|---|---|
| `POST /partidos` | Cargar el resultado de un partido |
| `GET /equipos/{id}/partidos` | Ver los partidos de un equipo |

Forma de un partido:

```json
{ "id": 1, "fecha": 1, "local": "camba-cua", "visitante": "river", "golesLocal": 2, "golesVisitante": 1 }
```

Los datos se guardan en memoria.

- Dónde: los dos endpoints en `src/Liga.Api/Program.cs`.
- Ejemplo a seguir: `GET /equipos` y `tests/Liga.Api.Tests/EquiposTests.cs`.
- E2E: un test con `[Trait("Category", "E2E")]`. Una sola prueba: cargar un resultado y verlo al consultar el equipo.

El pedido está incompleto a propósito: descubrí qué falta decidir.

Probar a mano: `dotnet run --project src/Liga.Api` (puerto 5080)

## Implementado: resultados y partidos

- `POST /partidos`: crea un partido jugado. El servidor asigna el `id` (máximo + 1) y responde `201`. Responde `400` si un equipo no existe, si local y visitante son iguales, si faltan goles o son negativos, o si la fecha es menor a 1.
- `GET /equipos/{id}/partidos`: partidos del equipo como local o visitante, ordenados por fecha e id, con los pendientes (goles `null`). Responde `404` si el equipo no existe.
- Spec: `specs/resultados-partidos/`.

Cómo probarlo:

1. `dotnet run --project src/Liga.Api` y abrir `http://localhost:5080/equipos/camba-cua/partidos`: ids 1, 6 y 9.
2. `POST /partidos` con `{"fecha":4,"local":"alvear","visitante":"river","golesLocal":3,"golesVisitante":1}`: `201` con id 13.
3. Tests: `dotnet test --filter "Category!=E2E"` y `dotnet test --filter "Category=E2E"`.
