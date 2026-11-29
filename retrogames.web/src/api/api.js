import axios from 'axios'

// Mantém a configuração das chamadas à API em um único lugar.
const api = axios.create({
  baseURL: '/api',
  withCredentials: true,
})

export default api
