// Mantém a navegação entre páginas simples e acessível.
function Paginacao({ pagina, totalPaginas, aoMudarPagina }) {
  if (totalPaginas <= 1) return null

  const paginas = Array.from({ length: totalPaginas }, (_, indice) => indice + 1)

  return (
    <nav aria-label="Paginação do catálogo">
      <ul className="pagination justify-content-center flex-wrap">
        <li className={`page-item ${pagina <= 1 ? 'disabled' : ''}`}>
          <button className="page-link" onClick={() => aoMudarPagina(pagina - 1)} disabled={pagina <= 1}>
            Anterior
          </button>
        </li>
        {paginas.map((numero) => (
          <li className={`page-item ${numero === pagina ? 'active' : ''}`} key={numero}>
            <button className="page-link" onClick={() => aoMudarPagina(numero)} aria-current={numero === pagina ? 'page' : undefined}>
              {numero}
            </button>
          </li>
        ))}
        <li className={`page-item ${pagina >= totalPaginas ? 'disabled' : ''}`}>
          <button className="page-link" onClick={() => aoMudarPagina(pagina + 1)} disabled={pagina >= totalPaginas}>
            Próxima
          </button>
        </li>
      </ul>
    </nav>
  )
}

export default Paginacao
