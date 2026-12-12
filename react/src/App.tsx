import { ListaEquipos } from './components/ListaEquipos'
import { TarjetaPartido } from './components/TarjetaPartido'
import equipos from './data/equipos.json'
import partidos from './data/partidos.json'

const partidosOrdenados = [...partidos].sort((a, b) => a.fecha - b.fecha || a.id - b.id)

export function App() {
  return (
    <main>
      <h1>Liga Correntina</h1>
      <ListaEquipos equipos={equipos} />
      <ul aria-label="Partidos">
        {partidosOrdenados.map((partido) => (
          <li key={partido.id}>
            <TarjetaPartido partido={partido} equipos={equipos} />
          </li>
        ))}
      </ul>
    </main>
  )
}
