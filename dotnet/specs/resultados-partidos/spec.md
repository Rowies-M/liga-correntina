# Resultados y partidos de un equipo

**Módulo:** dotnet
**Estado:** implementada

## Problema
No hay forma de cargar el resultado de un partido ni de ver los partidos de un equipo por la API.

## Decisiones
- `POST /partidos` crea un partido nuevo ya jugado. El cuerpo usa el record `Partido` existente; su `id` se ignora y lo asigna el servidor (máximo + 1). Responde `201` con el partido.
- Validación (`400` con `ValidationProblem`): `local` y `visitante` existen y son distintos, goles obligatorios y `>= 0`, `fecha >= 1`. Un campo faltante llega como `null` o `0` y cae en estas mismas validaciones.
- No se validan duplicados.
- `GET /equipos/{id}/partidos` devuelve los partidos donde juega de local o visitante, ordenados por fecha (y por id). Incluye pendientes con goles `null`.
- Equipo inexistente: `404`. Equipo sin partidos: `200 []` (supuesto, sin test propio).
- Datos en memoria: se pierden al reiniciar.
- Ubicación: los dos endpoints van en `Program.cs`, como `GET /equipos`, junto con los datos en memoria y los records existentes. Cumple `docs/estandares/dotnet.md` (Arquitectura): `Program.cs` tiene hoy 41 líneas y debe quedar en 150 o menos. Sin modelos nuevos, sin mover datos, sin refactors.
- Un solo E2E para las dos historias, como pide el README: cargar un resultado y verlo al consultar el equipo.

## Historias de usuario

| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | organizador de la liga | cargar el resultado de un partido | que quede registrado |
| HU-2 | hincha | ver los partidos de un equipo | saber cómo le fue y qué le falta jugar |

## Criterios de aceptación

| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-1 | los 12 partidos iniciales | `POST /partidos` con fecha 4, `alvear` 3 - `river` 1 | `201` y el partido con `id` 13 y esos datos |
| CA-2 | HU-1 | los equipos de la liga | `POST /partidos` con, por separado: local inexistente; visitante inexistente; local y visitante iguales; goles locales negativos; goles visitantes negativos; goles locales faltantes; goles visitantes faltantes; fecha 0 | `400` en cada caso |
| CA-3 | HU-2 | `camba-cua` juega los partidos 1, 6 y 9 | `GET /equipos/camba-cua/partidos` | `200` con ids 1, 6, 9 en ese orden; el 9 con goles `null` |
| CA-4 | HU-2 | no existe el equipo `san-lorenzo` | `GET /equipos/san-lorenzo/partidos` | `404` |

## Fuera de alcance
- Completar el resultado de un partido pendiente existente.
- Editar o borrar partidos, duplicados, persistencia, tabla de posiciones.
- Migrar endpoints a `Endpoints/` (según el estándar, solo cuando `Program.cs` supere 150 líneas, como tarea aparte).
