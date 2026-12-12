import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import equipos from '../data/equipos.json'
import type { Partido } from '../types'
import { TarjetaPartido } from './TarjetaPartido'

const GANA_LOCAL: Partido = { id: 1, fecha: 1, local: 'camba-cua', visitante: 'river', golesLocal: 2, golesVisitante: 1 }
const GANA_VISITANTE: Partido = { id: 4, fecha: 1, local: 'curupay', visitante: 'sportivo', golesLocal: 0, golesVisitante: 2 }
const EMPATE: Partido = { id: 2, fecha: 1, local: 'mandiyu', visitante: 'boca', golesLocal: 1, golesVisitante: 1 }
const PENDIENTE: Partido = { id: 9, fecha: 3, local: 'camba-cua', visitante: 'mandiyu', golesLocal: null, golesVisitante: null }

describe('TarjetaPartido', () => {
  it('CA-1 muestra fecha, equipos, goles y que ganó el local', () => {
    render(<TarjetaPartido partido={GANA_LOCAL} equipos={equipos} />)

    expect(screen.getByText('Fecha 1')).toBeInTheDocument()
    expect(screen.getByText('Camba Cuá FC')).toBeInTheDocument()
    expect(screen.getByText('River Plate')).toBeInTheDocument()
    expect(screen.getByText('2')).toBeInTheDocument()
    expect(screen.getByText('1')).toBeInTheDocument()
    expect(screen.getByText('Ganó Camba Cuá FC')).toBeInTheDocument()
  })

  it('CA-2 muestra que ganó el visitante', () => {
    render(<TarjetaPartido partido={GANA_VISITANTE} equipos={equipos} />)

    expect(screen.getByText('Ganó Sportivo')).toBeInTheDocument()
  })

  it('CA-3 muestra empate y no indica ganador', () => {
    render(<TarjetaPartido partido={EMPATE} equipos={equipos} />)

    expect(screen.getByText('Empate')).toBeInTheDocument()
    expect(screen.queryByText(/Ganó/)).not.toBeInTheDocument()
  })

  it('CA-4 muestra un partido pendiente sin goles', () => {
    render(<TarjetaPartido partido={PENDIENTE} equipos={equipos} />)

    expect(screen.getByText('vs')).toBeInTheDocument()
    expect(screen.getByText('Pendiente')).toBeInTheDocument()
    expect(screen.queryByText('null')).not.toBeInTheDocument()
    expect(screen.queryByText('0')).not.toBeInTheDocument()
  })
})
