// Apresenta estados comuns das telas que carregam dados.
export function Carregando({ texto = 'Carregando...' }) {
  return (
    <div className="py-5 text-center" role="status">
      <span className="spinner-border spinner-border-sm me-2" aria-hidden="true" />
      {texto}
    </div>
  )
}

export function MensagemErro({ mensagem, aoTentarNovamente }) {
  return (
    <div className="alert alert-danger" role="alert">
      <p className="mb-2">{mensagem}</p>
      {aoTentarNovamente && (
        <button className="btn btn-outline-danger btn-sm" onClick={aoTentarNovamente}>
          Tentar novamente
        </button>
      )}
    </div>
  )
}

export function EstadoVazio({ mensagem = 'Nenhum resultado encontrado.' }) {
  return <div className="alert alert-light border text-center">{mensagem}</div>
}
