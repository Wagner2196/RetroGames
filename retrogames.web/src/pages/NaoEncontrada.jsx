import { Link } from 'react-router-dom'

// Mostra uma saída clara quando o endereço não corresponde a uma rota.
function NaoEncontrada() {
  return (
    <section className="container py-5 text-center">
      <p className="display-1 fw-bold text-primary">404</p>
      <h1 className="h2">Página não encontrada</h1>
      <p className="text-body-secondary">Confira o endereço ou volte ao catálogo.</p>
      <Link className="btn btn-primary" to="/">Ir para o catálogo</Link>
    </section>
  )
}

export default NaoEncontrada
