# React: tarjeta de resultado

**Pedido:** "Quiero ver cada partido en una tarjeta, y que se note quién ganó."

- Datos: `src/data/partidos.json` y `src/data/equipos.json`.
- Dónde: un componente nuevo `src/components/TarjetaPartido.tsx`, mostrado en `src/App.tsx`.
- Ejemplo a seguir: `src/components/ListaEquipos.tsx` y su test.
- E2E: en `e2e/`.

El pedido está incompleto a propósito: descubrí qué falta decidir.

Probar a mano: `npm run dev`

## Implementado: tarjeta de resultado

- La portada muestra los 12 partidos en tarjetas, debajo de los equipos, ordenados por fecha y luego por id.
- Cada tarjeta muestra la fecha, los equipos y los goles. Si hay ganador dice "Ganó \<nombre\>" y su nombre va en negrita; si no, "Empate". Los partidos sin jugar muestran "vs" y "Pendiente".
- Spec: `specs/tarjeta-partido/`.

Cómo probarlo:

1. `npm run dev`: la tarjeta del partido 1 dice "Ganó Camba Cuá FC".
2. `npm test` y `npm run e2e` (la primera vez, `npx playwright install chromium`).
