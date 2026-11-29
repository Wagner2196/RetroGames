// Traduz falhas da API em mensagens que podem aparecer na tela.
export function obterMensagemErro(erro) {
  return erro.response?.data?.errorMessage
    || 'Não foi possível conectar ao servidor.'
}
