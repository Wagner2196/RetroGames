import { NavLink, Outlet } from 'react-router-dom'

// Mantém o menu e o rodapé visíveis em todas as rotas.
function Layout() {
  return (
    <div className="d-flex min-vh-100 flex-column">
      <nav className="navbar navbar-expand-lg navbar-dark bg-dark">
        <div className="container">
          <NavLink className="navbar-brand marca-retrogames" to="/">
            RetroGames
          </NavLink>
          <button
            className="navbar-toggler"
            type="button"
            data-bs-toggle="collapse"
            data-bs-target="#menu-principal"
            aria-controls="menu-principal"
            aria-expanded="false"
            aria-label="Abrir menu"
          >
            <span className="navbar-toggler-icon" />
          </button>
          <div className="collapse navbar-collapse" id="menu-principal">
            <div className="navbar-nav ms-auto">
              <NavLink className="nav-link" to="/">
                Catálogo
              </NavLink>
            </div>
          </div>
        </div>
      </nav>

      <main className="flex-grow-1">
        <Outlet />
      </main>

      <footer className="border-top bg-white py-4 text-center text-body-secondary">
        <div className="container">RetroGames · catálogo de jogos clássicos</div>
      </footer>
    </div>
  )
}

export default Layout
