import type { Equipo, Partido } from '../types'

type Resultado = 'local' | 'visitante' | 'empate' | 'pendiente'

const TEXTO_GANO = 'Ganó'
const TEXTO_EMPATE = 'Empate'
const TEXTO_PENDIENTE = 'Pendiente'
const TEXTO_VS = 'vs'
const SEPARADOR_GOLES = '-'

export function resultadoPartido(partido: Partido): Resultado {
  const { golesLocal, golesVisitante } = partido
  if (golesLocal === null || golesVisitante === null) return 'pendiente'
  if (golesLocal > golesVisitante) return 'local'
  if (golesVisitante > golesLocal) return 'visitante'
  return 'empate'
}

// Si el id no está en la lista de equipos, se muestra el id.
function nombreEquipo(id: string, equipos: Equipo[]): string {
  return equipos.find((equipo) => equipo.id === id)?.nombre ?? id
}

export function TarjetaPartido({ partido, equipos }: { partido: Partido; equipos: Equipo[] }) {
  const resultado = resultadoPartido(partido)
  const local = nombreEquipo(partido.local, equipos)
  const visitante = nombreEquipo(partido.visitante, equipos)
  const leyendas: Record<Resultado, string> = {
    local: `${TEXTO_GANO} ${local}`,
    visitante: `${TEXTO_GANO} ${visitante}`,
    empate: TEXTO_EMPATE,
    pendiente: TEXTO_PENDIENTE,
  }

  return (
    <article aria-label={`Partido ${partido.id}`}>
      <p>{`Fecha ${partido.fecha}`}</p>
      <p>
        {resultado === 'local' ? <strong>{local}</strong> : <span>{local}</span>}{' '}
        {resultado === 'pendiente' ? (
          <span>{TEXTO_VS}</span>
        ) : (
          <>
            <span>{partido.golesLocal}</span> {SEPARADOR_GOLES} <span>{partido.golesVisitante}</span>
          </>
        )}{' '}
        {resultado === 'visitante' ? <strong>{visitante}</strong> : <span>{visitante}</span>}
      </p>
      <p>{leyendas[resultado]}</p>
    </article>
  )
}
