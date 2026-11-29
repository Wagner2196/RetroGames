import { Link } from 'react-router-dom'
import { formatarPreco } from '../lib/formato.js'

// Mostra os dados resumidos de um jogo no catálogo.
function CardJogo({ jogo }) {
  return (
    <article className="card cartao-jogo h-100 shadow-sm">
      <div className="card-body d-flex flex-column">
        <div className="d-flex justify-content-between gap-2">
          <span className="badge text-bg-secondary">{jogo.nomePlataforma}</span>
          <span className="small text-body-secondary">{jogo.anoLancamento}</span>
        </div>
        <h2 className="h5 mt-3">{jogo.nome}</h2>
        <p className="small text-body-secondary mb-2">{jogo.descricaoCondicao}</p>
        <div className="d-flex flex-wrap gap-1 mb-3">
          {jogo.generos?.map((genero) => (
            <span className="badge rounded-pill text-bg-light border" key={genero}>
              {genero}
            </span>
          ))}
        </div>
        <div className="mt-auto">
          <p className="h5 texto-monoide mb-1">{formatarPreco(jogo.preco)}</p>
          {jogo.estoque > 0 ? (
            <p className="small text-body-secondary">Em estoque: {jogo.estoque}</p>
          ) : (
            <p className="small text-danger">Esgotado</p>
          )}
          <Link className="btn btn-outline-primary w-100" to={`/jogos/${jogo.id}`}>
            Ver detalhes
          </Link>
        </div>
      </div>
    </article>
  )
}

export default CardJogo
