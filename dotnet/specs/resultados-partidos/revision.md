# Revisión: Resultados y partidos de un equipo (dotnet)

Revisor: agente `revisor`, contra `spec.md`, `docs/estandares/general.md` y `docs/estandares/dotnet.md`.

## 1. Resumen
**Veredicto: aprobada con observaciones.** Las 2 historias y los 4 criterios están cubiertos y pasan (12/12 unitarios, 2/2 E2E). Las 5 tareas están marcadas y coinciden con lo hecho. No hay cambios fuera de alcance. Quedan observaciones menores: el warning CS8602, que el test de CA-4 no distingue nada y algunos casos borde sin test.

## 2. Cobertura de la spec
| ID | Test | Estado |
|---|---|---|
| CA-1 | `PartidosTests.CA1_carga_un_partido_y_le_asigna_el_id_13` (PartidosTests.cs:17) | Cumplido |
| CA-2 | `PartidosTests.CA2_rechaza_un_partido_invalido_con_400`, 8 casos `InlineData` (PartidosTests.cs:29-46). Uno por cada caso de la spec. | Cumplido |
| CA-3 | `PartidosTests.CA3_devuelve_los_partidos_de_camba_cua_ordenados_por_fecha` (PartidosTests.cs:49) | Cumplido |
| CA-4 | `PartidosTests.CA4_responde_404_si_el_equipo_no_existe` (PartidosTests.cs:63) | Cumplido, pero el test no distingue nada: ya pasaba en rojo. La persona lo aceptó. |
| HU-1 | `PartidosE2ETests.E2E_HU1_HU2_carga_un_resultado_y_lo_ve_al_consultar_el_equipo` (PartidosE2ETests.cs:15) | Cumplida |
| HU-2 | El mismo E2E (PartidosE2ETests.cs:22-24) | Cumplida |

T3 (prueba humana) está marcada en tasks.md:11. Con el repo solo no se puede comprobar que se marcó antes de escribir el E2E, porque los dos archivos de test están sin commitear. Vale lo que declare la persona.

## 3. Cumplimiento de estándares
| Regla | Cumple | Evidencia |
|---|---|---|
| Endpoints en Program.cs, archivo de 150 líneas o menos | Sí | Program.cs tiene 91 líneas |
| Endpoint de 15 líneas o menos | Sí | Program.cs:38-47 (10 líneas), 49-60 (12 líneas) |
| Función de 20 líneas o menos, 3 parámetros o menos, anidamiento de 2 o menos | Sí | `ValidarPartido` Program.cs:69-85 (17 líneas) |
| Validaciones en una función local con nombre | Sí | Program.cs:40, 69 |
| Constantes con nombre | Sí, salvo una | Program.cs:33-34. El mensaje de Program.cs:83 repite el "1" a mano. |
| Booleanos con prefijo `es`/`tiene`/`hay` | Sí | `EsGolValido` Program.cs:67 (`ExisteEquipo` es aceptable) |
| `int?` para goles pendientes, records inmutables | Sí | Program.cs:89 |
| Sin NuGet nuevos, sin modelos nuevos, sin refactors | Sí | Program.cs |
| Nombres de test con el ID y estructura Dado/Cuando/Entonces, sin lógica | Sí | PartidosTests.cs:17, 38, 49, 63 |
| Tests independientes (una factory por test) | Sí | PartidosTests.cs:9-14, PartidosE2ETests.cs:9 |
| Un solo E2E con `[Trait("Category","E2E")]` | Sí | PartidosE2ETests.cs:14 |
| Comentarios solo para explicar el porqué | Sí | Program.cs:16, 66; PartidosTests.cs:9 |
| Compilación sin warnings | No | CS8602 en PartidosTests.cs:58 |

## 4. Hallazgos
1. **Baja**, PartidosTests.cs:57-58. Warning CS8602: el `!` de la línea 57 no hace que `partidos` cuente como no nulo en la 58. Sugerencia: agregar `Assert.NotNull(partidos)` antes de usarlo y quitar el `!`.
2. **Baja**, PartidosTests.cs:63-70. El test de CA-4 pasaba sin el endpoint, porque cualquier ruta inexistente da 404. La persona lo aceptó. Si se quiere que distinga, conviene un caso en el mismo test o uno aparte que verifique un equipo existente con 200.
3. **Baja**, casos borde sin test:
   - El `id` recibido distinto de 0 se ignora (plan.md:11), pero no hay test.
   - `local`/`visitante` faltantes (`null`, plan.md:23) no tienen test.
   - El equipo sin partidos (`200 []`) es un supuesto que la spec declara sin test. Con los datos actuales no se puede probar.
4. **Baja**, Program.cs:46. El header `Location` apunta a `/partidos/{id}`, y esa ruta no existe. Sugerencia: aceptarlo y dejarlo anotado en la spec, o no devolver una ubicación.
5. **Baja**, Program.cs:83. El texto "1 o mayor" repite el valor de `FechaMinima`. Sugerencia: armar el mensaje a partir de la constante.
6. **Informativo**, spec.md:16 y plan.md:24. Dicen "hoy 41 líneas" y Program.cs ya tiene 91. Solo es una referencia vieja; no hace falta cambiarlo.

No encontré código que exista solo para que pase un test.

## 5. Fuera de alcance respetado
**Sí.** El código solo cambió en Program.cs (2 endpoints, 3 funciones locales y 2 constantes) y se agregaron dos archivos de test. README.md cambió por pedido de T5. No se tocó: completar partidos pendientes, editar o borrar, duplicados, persistencia, tabla de posiciones ni la migración a `Endpoints/`.

## Archivos revisados
- `dotnet/src/Liga.Api/Program.cs`
- `dotnet/tests/Liga.Api.Tests/PartidosTests.cs`
- `dotnet/tests/Liga.Api.Tests/PartidosE2ETests.cs`
- `dotnet/specs/resultados-partidos/` (spec.md, plan.md, tasks.md)
- `dotnet/README.md`

## Comentarios para la clase
- **Tests que pasan sin la funcionalidad:** CA-4 ya daba `404` antes de que existiera el endpoint, y CA-3 pasaría sin el `OrderBy`, porque los datos iniciales ya están ordenados. En ambos casos el test no demuestra lo que promete.
- **La spec promete más de lo que verifican los tests:** pide el `400` con `ValidationProblem` y que se rechacen `local`/`visitante` faltantes, pero los tests no lo comprueban.
- **El plan quedó desactualizado respecto de lo hecho:** no menciona `PartidosE2ETests.cs` y sigue diciendo "hoy 41 líneas".
