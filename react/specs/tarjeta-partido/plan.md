# Plan: Tarjeta de resultado de cada partido

**Módulo:** react
**Spec:** `spec.md`

## Archivo de código
- `react/src/components/TarjetaPartido.tsx` (tests en `TarjetaPartido.test.tsx`, al lado). `App.tsx` solo para mostrar la lista.

## Enfoque
- `TarjetaPartido` recibe por props el `partido` y los `equipos`, y busca los nombres.
- `resultadoPartido(partido)` (pura, fuera del componente) decide `'local'`, `'visitante'`, `'empate'` o `'pendiente'`.
- Según el resultado: "Ganó \<nombre\>" con el ganador en `<strong>`, "Empate", o "vs" + "Pendiente" sin goles.
- `App.tsx` agrega `<ul aria-label="Partidos">` con un `<li key={partido.id}>` por partido.
- El orden por fecha y luego por id se hace en `App.tsx`, en una sola línea al armar la lista. Sin test propio.

## Estándares que aplican
- Componente ≤ 60 líneas, props ≤ 5, función ≤ 20 líneas. `import type` para tipos, `strict`, sin `any`.
- Lista con `key` estable (`id`). Sin hooks, estado ni librerías nuevas.
- Tests con Testing Library por rol o texto, nunca por clase CSS. E2E con Playwright en `e2e/`.

## Riesgos y casos borde
- CA-3: verificar que no aparece "Ganó" en la tarjeta del empate.
- CA-4: goles `null` no deben mostrarse como "null" ni "0".
