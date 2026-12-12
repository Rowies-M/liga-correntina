# Revisión: Tarjeta de resultado de cada partido (react)

Revisor: agente `revisor`, contra `spec.md`, `docs/estandares/general.md` y `docs/estandares/react.md`.

## 1. Resumen
**Veredicto: aprobada con observaciones.** Los 4 criterios y las 2 historias tienen test. Las 5 tareas están marcadas y coinciden con lo hecho. El estado de la spec es `implementada` y el README está actualizado. Las observaciones son de importancia baja o informativa: textos literales sueltos, la negrita sin test y el aria-label agregado para el E2E.

## 2. Cobertura de la spec
| ID | Test | Estado |
|---|---|---|
| CA-1 | `react/src/components/TarjetaPartido.test.tsx:13` (fecha, nombres, goles 2 y 1, "Ganó Camba Cuá FC") | Cumplido |
| CA-2 | `TarjetaPartido.test.tsx:24` ("Ganó Sportivo") | Cumplido |
| CA-3 | `TarjetaPartido.test.tsx:30` ("Empate" y sin "Ganó") | Cumplido |
| CA-4 | `TarjetaPartido.test.tsx:37` ("vs", "Pendiente", sin "null" ni "0") | Cumplido |
| HU-1 | `react/e2e/partidos.spec.ts:3` (12 tarjetas en la lista "Partidos") | Cumplida |
| HU-2 | `react/e2e/partidos.spec.ts:7` (la tarjeta "Partido 1" contiene "Ganó Camba Cuá FC") | Cumplida |

## 3. Cumplimiento de estándares
| Regla | Cumple | Evidencia |
|---|---|---|
| `import type` para tipos | Sí | `TarjetaPartido.tsx:1`, `TarjetaPartido.test.tsx:4` |
| Sin `any`, `strict` | Sí | `tsc --noEmit` sin errores; no hay `any` |
| Lógica pura fuera del componente | Sí | `TarjetaPartido.tsx:11-17`, `TarjetaPartido.tsx:20-22` |
| Props ≤ 5 | Sí (2) | `TarjetaPartido.tsx:24` |
| Componente ≤ 60 líneas | Sí (29) | `TarjetaPartido.tsx:24-52` |
| Función ≤ 20 líneas (general) | No aplica al componente: gana el límite de 60 del módulo | `TarjetaPartido.tsx:24-52` |
| Archivo ≤ 150 / test ≤ 200 | Sí (52 / 45) | — |
| Anidamiento ≤ 2 | Sí | `TarjetaPartido.tsx:13-16` |
| `key` estable (id) | Sí | `App.tsx:15` |
| Sin hooks, estado, fetch ni librerías nuevas | Sí | `App.tsx:3-4` importa los JSON |
| Sin textos mágicos | Parcial | `TarjetaPartido.tsx:36-37`, `App.tsx:13` |
| Un test por CA con su ID en el nombre | Sí | `TarjetaPartido.test.tsx:13,24,30,37` |
| Sin lógica dentro de los tests | Sí | — |
| Testing Library por texto o rol, nunca por clase | Sí | tests y E2E |
| Un solo E2E en `e2e/<tema>.spec.ts` | Sí | `react/e2e/partidos.spec.ts` |
| Nombres de archivo sin tildes ni ñ | Sí | — |

## 4. Hallazgos
1. **Baja**, `TarjetaPartido.tsx:36-37` y `App.tsx:13`, estándar general "sin textos mágicos". Los textos "Ganó", "Empate", "Pendiente", "vs" y "-" son constantes, pero "Fecha", "Partido" y "Partidos" quedaron como literales. La regla se aplica de forma despareja.
2. **Baja**, `TarjetaPartido.tsx:39,47`, decisión de la spec (línea 12): ganador en negrita y sin resaltado en el empate. Ningún test verifica la negrita (`<strong>`). Tampoco se verifica que el empate no resalte a ningún equipo. Ningún CA lo exige, pero es una decisión de la spec y queda como caso borde sin test.
3. **Informativa**, `TarjetaPartido.tsx:36`. El `aria-label` "Partido N" no estaba en el plan; se agregó en T2 para que el E2E pueda ubicar la tarjeta. Existe para el E2E, pero también da nombre accesible al `<article>` y se informó a la persona. No es código muerto.
4. **Informativa**, `react/e2e/partidos.spec.ts:7`. El `exact: true` se agregó en T4 con autorización de la persona. No cambia lo que se verifica, porque 'Partido 1' también coincidía con 10, 11 y 12.
5. **Informativa**, `App.tsx:6` y `TarjetaPartido.tsx:21`. El orden y el fallback al id no tienen test, como la spec acepta (línea 10 y línea 11).
6. **Informativa**, `react/specs/tarjeta-partido/tasks.md:11`. T3 está marcada. Los archivos no permiten verificar que se marcó antes de escribir el E2E; según el contexto recibido, T4 vino después del OK.
7. **Informativa**. En el árbol de trabajo hay cambios en `dotnet/`. No son parte de esta tarea, y en ella no se ve nada de dotnet.

## 5. Fuera de alcance respetado
**Sí.**
- No hay agrupación, filtro, búsqueda, carga de resultados ni tabla de posiciones.
- No hay hooks, `fetch` ni estado: los datos se importan del JSON.
- `App.tsx` solo agrega la lista y la línea de orden.
- `ListaEquipos` se sigue usando igual en `App.tsx:12`.
- Los archivos no muestran cambios en el E2E existente (`react/e2e/inicio.spec.ts`), aunque no se comparó contra git.

## Comentarios para la clase
- **Textos fijos:** algunos textos (`Fecha`, `Partido` y `Partidos`) quedaron escritos directamente en el código, en lugar de estar en constantes. Es una observación del estándar general para tener en cuenta en próximas tareas.
- **Negrita del ganador:** la spec define que el ganador debe mostrarse en negrita, pero ningún test verifica ese detalle. Es una diferencia entre lo especificado y lo que comprueban los tests.
- **Trazabilidad entre criterios e historias:** el contenido de la tarjeta (fecha, nombres y goles) es de HU-1, pero lo verifica CA-1, que está asignado a HU-2. HU-1 queda cubierta solo por el caso pendiente (CA-4).
- **Comportamiento que ningún test detecta:** el orden se hace en `App.tsx`, pero como `partidos.json` ya viene ordenado, ningún test fallaría si se quitara. Es el mismo patrón que CA-3 en .NET.
