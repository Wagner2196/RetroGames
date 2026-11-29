import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { jogoApi } from '../../api/servicos.js'
import { obterMensagemErro } from '../../api/erros.js'
import { Carregando, MensagemErro } from '../../components/MensagensEstado.jsx'
import { formatarPreco } from '../../lib/formato.js'

// Busca e apresenta um jogo usando o identificador que está na rota.
function DetalheJogo() {
  const { id } = useParams()
  const [jogo, definirJogo] = useState(null)
  const [tentativa, definirTentativa] = useState(0)
  const [consultaConcluida, definirConsultaConcluida] = useState('')
  const [resultadoErro, definirResultadoErro] = useState(null)
  const chaveConsulta = `${id}:${tentativa}`
  const carregando = consultaConcluida !== chaveConsulta
  const erro = resultadoErro?.chave === chaveConsulta ? resultadoErro.mensagem : ''

  useEffect(() => {
    let ativa = true

    async function buscarJogo() {
      try {
        const resultado = await jogoApi.buscarPorId(id)
        if (ativa) {
          definirJogo(resultado)
          definirResultadoErro(null)
        }
      } catch (falha) {
        if (ativa) {
          definirJogo(null)
          definirResultadoErro({
            chave: chaveConsulta,
            mensagem: obterMensagemErro(falha),
          })
        }
      } finally {
        if (ativa) definirConsultaConcluida(chaveConsulta)
      }
    }

    buscarJogo()
    return () => { ativa = false }
  }, [id, tentativa, chaveConsulta])

  return (
    <section className="container py-5">
      <Link className="btn btn-link px-0 mb-3" to="/">← Voltar ao catálogo</Link>
      {carregando ? (
        <Carregando texto="Carregando detalhes do jogo..." />
      ) : erro ? (
        <MensagemErro mensagem={erro} aoTentarNovamente={() => definirTentativa((atual) => atual + 1)} />
      ) : jogo && (
        <article className="card border-0 shadow-sm">
          <div className="card-body p-4 p-lg-5">
            <div className="d-flex flex-wrap gap-2 mb-3">
              <span className="badge text-bg-primary">{jogo.nomePlataforma}</span>
              <span className="badge text-bg-secondary">{jogo.descricaoCondicao}</span>
            </div>
            <h1 className="display-5 fw-bold">{jogo.nome}</h1>
            <p className="text-body-secondary">Lançado em {jogo.anoLancamento}</p>

            {jogo.descricao?.trim() && (
              <p className="lead my-4">{jogo.descricao}</p>
            )}

            <h2 className="h6 text-uppercase text-body-secondary">Gêneros</h2>
            <div className="d-flex flex-wrap gap-2 mb-4">
              {jogo.generos?.length ? jogo.generos.map((genero) => (
                <span className="badge rounded-pill text-bg-light border" key={genero.id}>
                  {genero.nome}
                </span>
              )) : <span className="text-body-secondary">Sem gêneros cadastrados.</span>}
            </div>

            <div className="border-top pt-4 d-flex flex-column flex-sm-row justify-content-between gap-3">
              <div>
                <p className="h3 texto-monoide mb-1">{formatarPreco(jogo.preco)}</p>
                {jogo.estoque > 0 ? (
                  <p className="text-body-secondary mb-0">Em estoque: {jogo.estoque}</p>
                ) : (
                  <p className="text-danger mb-0">Esgotado</p>
                )}
              </div>
            </div>
          </div>
        </article>
      )}
    </section>
  )
}

export default DetalheJogo
