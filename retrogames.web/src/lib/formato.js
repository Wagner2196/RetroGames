const formatadorPreco = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
})

// Exibe preços no formato brasileiro, como R$ 199,90.
export function formatarPreco(valor) {
  return formatadorPreco.format(valor)
}
