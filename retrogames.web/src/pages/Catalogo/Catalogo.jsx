import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { generoApi, jogoApi, plataformaApi } from '../../api/servicos.js'
import { obterMensagemErro } from '../../api/erros.js'
import CardJogo from '../../components/CardJogo.jsx'
import Paginacao from '../../components/Paginacao.jsx'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado.jsx'

const tamanhoPagina = 12

// Guarda o texto digitado até o usuário enviar a busca.
function FormularioBusca({ buscaInicial, aoBuscar }) {
  const [busca, definirBusca] = useState(buscaInicial)

  function enviarBusca(evento) {
    evento.preventDefault()
    aoBuscar(busca.trim())
  }

  return (
    <form className="d-flex gap-2" role="search" onSubmit={enviarBusca}>
      <label className="visually-hidden" htmlFor="busca-jogo">Buscar jogo</label>
      <input
        className="form-control"
        id="busca-jogo"
        type="search"
        placeholder="Buscar por nome"
        value={busca}
        onChange={(evento) => definirBusca(evento.target.value)}
      />
      <button className="btn btn-primary" type="submit">Buscar</button>
    </form>
  )
}

// Lê os filtros da URL para que links e botão Voltar preservem a busca.
function Catalogo() {
  const [parametros, definirParametros] = useSearchParams()
  const buscaUrl = parametros.get('busca') ?? ''
  const plataformaUrl = parametros.get('idPlataforma') ?? ''
  const generoUrl = parametros.get('idGenero') ?? ''
  const paginaUrl = Number(parametros.get('pagina')) || 1

  const [jogos, definirJogos] = useState([])
  const [totalPaginas, definirTotalPaginas] = useState(0)
  const [plataformas, definirPlataformas] = useState([])
  const [generos, definirGeneros] = useState([])
  const [tentativaFiltros, definirTentativaFiltros] = useState(0)
  const [filtrosConcluidos, definirFiltrosConcluidos] = useState(-1)
  const [erroFiltros, definirErroFiltros] = useState(null)
  const [tentativaJogos, definirTentativaJogos] = useState(0)
  const [consultaConcluida, definirConsultaConcluida] = useState('')
  const [erroConsulta, definirErroConsulta] = useState(null)

  const chaveConsulta = JSON.stringify([
    buscaUrl,
    plataformaUrl,
    generoUrl,
    paginaUrl,
    tentativaJogos,
  ])
  const carregandoJogos = consultaConcluida !== chaveConsulta
  const carregandoFiltros = filtrosConcluidos !== tentativaFiltros
  const mensagemErroFiltros = erroFiltros?.tentativa === tentativaFiltros
    ? erroFiltros.mensagem
    : ''
  const mensagemErroJogos = erroConsulta?.chave === chaveConsulta
    ? erroConsulta.mensagem
    : ''

  // Carrega as opções dos filtros uma vez ao abrir o catálogo.
  useEffect(() => {
    let ativa = true

    async function buscarFiltros() {
      try {
        const [listaPlataformas, listaGeneros] = await Promise.all([
          plataformaApi.listar(),
          generoApi.listar(),
        ])
        if (ativa) {
          definirPlataformas(listaPlataformas)
          definirGeneros(listaGeneros)
          definirErroFiltros(null)
        }
      } catch (erro) {
        if (ativa) {
          definirErroFiltros({
            tentativa: tentativaFiltros,
            mensagem: obterMensagemErro(erro),
          })
        }
      } finally {
        if (ativa) definirFiltrosConcluidos(tentativaFiltros)
      }
    }

    buscarFiltros()
    return () => { ativa = false }
  }, [tentativaFiltros])

  // Busca jogos sempre que um filtro ou a página muda na URL.
  useEffect(() => {
    let ativa = true

    async function buscarJogos() {
      try {
        const resultado = await jogoApi.listar({
          busca: buscaUrl || undefined,
          idPlataforma: plataformaUrl || undefined,
          idGenero: generoUrl || undefined,
          pagina: paginaUrl,
          tamanhoPagina,
        })
        if (ativa) {
          definirJogos(resultado.itens ?? [])
          definirTotalPaginas(resultado.totalPaginas ?? 0)
          definirErroConsulta(null)
        }
      } catch (erro) {
        if (ativa) {
          definirErroConsulta({
            chave: chaveConsulta,
            mensagem: obterMensagemErro(erro),
          })
        }
      } finally {
        if (ativa) definirConsultaConcluida(chaveConsulta)
      }
    }

    buscarJogos()
    return () => { ativa = false }
  }, [buscaUrl, plataformaUrl, generoUrl, paginaUrl, tentativaJogos, chaveConsulta])

  function atualizarParametro(nome, valor) {
    definirParametros((atuais) => {
      const novos = new URLSearchParams(atuais)
      if (valor) novos.set(nome, valor)
      else novos.delete(nome)
      novos.set('pagina', '1')
      return novos
    })
  }

  function mudarPagina(novaPagina) {
    definirParametros((atuais) => {
      const novos = new URLSearchParams(atuais)
      novos.set('pagina', String(novaPagina))
      return novos
    })
  }

  return (
    <>
      <section className="faixa-destaque py-5">
        <div className="container py-2">
          <p className="text-uppercase small fw-semibold mb-2">Sua próxima aventura começa aqui</p>
          <h1 className="display-5 fw-bold">Clássicos que nunca saem de jogo.</h1>
          <p className="lead mb-0">Explore o catálogo RetroGames e encontre seu próximo favorito.</p>
        </div>
      </section>

      <section className="container py-5" aria-labelledby="titulo-catalogo">
        <div className="d-flex flex-column flex-md-row justify-content-between align-items-md-end gap-3 mb-4">
          <div>
            <p className="text-primary fw-semibold mb-1">ACERVO RETRO</p>
            <h2 className="h2 mb-0" id="titulo-catalogo">Catálogo de jogos</h2>
          </div>
          <FormularioBusca
            key={buscaUrl}
            buscaInicial={buscaUrl}
            aoBuscar={(valor) => atualizarParametro('busca', valor)}
          />
        </div>

        {mensagemErroFiltros && (
          <MensagemErro
            mensagem={mensagemErroFiltros}
            aoTentarNovamente={() => definirTentativaFiltros((atual) => atual + 1)}
          />
        )}

        <div className="row g-3 mb-4">
          <div className="col-12 col-md-6">
            <label className="form-label" htmlFor="filtro-plataforma">Plataforma</label>
            <select
              className="form-select"
              id="filtro-plataforma"
              value={plataformaUrl}
              disabled={carregandoFiltros}
              onChange={(evento) => atualizarParametro('idPlataforma', evento.target.value)}
            >
              <option value="">Todas as plataformas</option>
              {plataformas.map((plataforma) => (
                <option value={plataforma.id} key={plataforma.id}>{plataforma.nome}</option>
              ))}
            </select>
          </div>
          <div className="col-12 col-md-6">
            <label className="form-label" htmlFor="filtro-genero">Gênero</label>
            <select
              className="form-select"
              id="filtro-genero"
              value={generoUrl}
              disabled={carregandoFiltros}
              onChange={(evento) => atualizarParametro('idGenero', evento.target.value)}
            >
              <option value="">Todos os gêneros</option>
              {generos.map((genero) => (
                <option value={genero.id} key={genero.id}>{genero.nome}</option>
              ))}
            </select>
          </div>
        </div>

        {carregandoJogos ? (
          <Carregando texto="Carregando jogos..." />
        ) : mensagemErroJogos ? (
          <MensagemErro
            mensagem={mensagemErroJogos}
            aoTentarNovamente={() => definirTentativaJogos((atual) => atual + 1)}
          />
        ) : jogos.length === 0 ? (
          <EstadoVazio mensagem="Não encontramos jogos com esses filtros." />
        ) : (
          <>
            <div className="row g-4">
              {jogos.map((jogo) => (
                <div className="col-12 col-sm-6 col-lg-4" key={jogo.id}>
                  <CardJogo jogo={jogo} />
                </div>
              ))}
            </div>
            <div className="mt-4">
              <Paginacao
                pagina={paginaUrl}
                totalPaginas={totalPaginas}
                aoMudarPagina={mudarPagina}
              />
            </div>
          </>
        )}
      </section>
    </>
  )
}

export default Catalogo
