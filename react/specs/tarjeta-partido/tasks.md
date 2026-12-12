# Tareas: Tarjeta de resultado de cada partido

**Módulo:** react
**Plan:** `plan.md`

Marcá `[x]` al terminar cada una. Orden fijo: rojo, verde, prueba humana, E2E, cierre.
Los unitarios se escriben **antes** del código (T1). Los E2E se escriben **después** del OK de la persona (T4), nunca antes.

- [x] T1 **Rojo** (testeador): CA-1, CA-2, CA-3, CA-4 en `TarjetaPartido.test.tsx`. Correr: tienen que fallar por falta de funcionalidad.
- [x] T2 **Verde** (codeador): código mínimo en `TarjetaPartido.tsx` y la lista en `App.tsx`. Correr: pasan los unitarios. Decir cómo probarlo a mano (menos de 5 líneas).
- [x] T3 **Prueba humana** (persona): prueba a mano y da el OK. **PARAR hasta el OK.** Solo la persona marca esta tarea.
- [x] T4 **E2E** (testeador): una sola prueba, HU-1 + HU-2, en `e2e/partidos.spec.ts`: 12 tarjetas y la del partido 1 dice "Ganó Camba Cuá FC". Correr: pasa.
- [x] T5 **Cierre y documentación** (codeador): agregar al `README.md` del módulo qué hace lo nuevo y cómo probarlo. Cambiar `spec.md` a `implementada`. Resumen final (menos de 8 líneas).
