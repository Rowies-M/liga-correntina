# Tarjeta de resultado de cada partido

**Módulo:** react
**Estado:** implementada

## Problema
La portada solo muestra los equipos. No se ven los partidos ni quién ganó cada uno.

## Decisiones
- Se muestran los 12 partidos de `src/data/partidos.json`, ordenados por fecha y, dentro de cada fecha, por id, en una lista `Partidos` debajo de la lista de equipos, que queda como está. El orden no tiene test propio.
- Cada tarjeta muestra "Fecha N", el nombre de cada equipo (desde `src/data/equipos.json`) y los goles. Si un id no tiene nombre, se muestra el id (supuesto, sin test propio).
- Ganador: la tarjeta dice "Ganó \<nombre\>" y el nombre del ganador va en negrita.
- Empate: la tarjeta dice "Empate" y no resalta a ningún equipo.
- Pendiente (goles `null`): sin goles, con "vs" entre los equipos y la leyenda "Pendiente".
- Lógica en una función pura `resultadoPartido(partido)` que devuelve `'local'`, `'visitante'`, `'empate'` o `'pendiente'`, en `TarjetaPartido.tsx`, fuera del componente.
- `App.tsx` se toca solo para mostrar la lista de tarjetas, como pide el README, y ordenar los partidos en una sola línea.
- Un unitario por criterio y un solo E2E (`e2e/partidos.spec.ts`): la portada muestra 12 tarjetas y la del partido 1 dice "Ganó Camba Cuá FC".

## Historias de usuario

| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | hincha | ver cada partido en una tarjeta | conocer los resultados y lo que falta jugar |
| HU-2 | hincha | que se note quién ganó cada partido | entender el resultado de un vistazo |

## Criterios de aceptación

| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-2 | el partido 1: Camba Cuá FC 2 - River Plate 1, fecha 1 | se muestra su tarjeta | dice "Fecha 1", los dos nombres con sus goles y "Ganó Camba Cuá FC" |
| CA-2 | HU-2 | el partido 4: Curupay 0 - Sportivo 2 | se muestra su tarjeta | dice "Ganó Sportivo" |
| CA-3 | HU-2 | el partido 2: Deportivo Mandiyú 1 - Boca Juniors 1 | se muestra su tarjeta | dice "Empate" y no dice "Ganó" |
| CA-4 | HU-1 | el partido 9: Camba Cuá FC vs Deportivo Mandiyú, goles `null` | se muestra su tarjeta | dice "vs" y "Pendiente", sin goles |

## Fuera de alcance
- Agrupar por fecha, filtrar o buscar partidos.
- Cargar o editar resultados, tabla de posiciones.
- Cambios en `ListaEquipos` o en el E2E existente.
- Hooks, `fetch` o estado: los datos se importan del JSON.
