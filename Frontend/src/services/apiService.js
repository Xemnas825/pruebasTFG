import axios from 'axios'

const API_BASE_URL = 'http://localhost:5000/api'

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json'
  }
})

export default {
  // Usuario endpoints
  async login(email, password) {
    return await apiClient.post('/Usuario/login', { email, password })
  },

  async register(nombreUsuario, email, password) {
    return await apiClient.post('/Usuario/registro', { nombreUsuario, email, password })
  },

  async getUsuario(id) {
    return await apiClient.get(`/Usuario/${id}`)
  },

  // Partida endpoints
  async getPartidasDisponibles() {
    return await apiClient.get('/Partida/disponibles')
  },

  async crearPartida(usuarioId, mapaId) {
    return await apiClient.post('/Partida/crear', { usuarioId, mapaId })
  },

  async unirsePartida(partidaId, usuarioId) {
    return await apiClient.post(`/Partida/unirse/${partidaId}`, { usuarioId })
  },

  async getPartida(partidaId) {
    return await apiClient.get(`/Partida/${partidaId}`)
  },

  async getEstadoPartida(partidaId) {
    return await apiClient.get(`/Partida/${partidaId}/estado`)
  },

  // Matchmaking endpoints
  async buscarPartida(usuarioId, mapaId) {
    return await apiClient.post('/Matchmaking/buscar', { usuarioId, mapaId })
  },

  async cancelarBusqueda(usuarioId) {
    return await apiClient.post('/Matchmaking/cancelar', { usuarioId })
  },

  // Mapa endpoints
  async getMapas() {
    return await apiClient.get('/Mapa')
  },

  async getMapa(id) {
    return await apiClient.get(`/Mapa/${id}`)
  },

  async getNodosMapa(mapaId) {
    return await apiClient.get(`/Mapa/${mapaId}/nodos`)
  },

  // Tropa endpoints
  async crearTropas(partidaId, usuarioId, nodoId, tipoTropa, cantidad) {
    return await apiClient.post('/Tropa/crear', { partidaId, usuarioId, nodoId, tipoTropa, cantidad })
  },

  async enviarTropas(partidaId, usuarioId, nodoOrigenId, nodoDestinoId, tipoTropa, cantidad) {
    return await apiClient.post('/Tropa/enviar', { partidaId, usuarioId, nodoOrigenId, nodoDestinoId, tipoTropa, cantidad })
  },

  // Combate endpoints
  async getCombatesPartida(partidaId) {
    return await apiClient.get(`/Combate/partida/${partidaId}`)
  },

  // Tier endpoints
  async getTiers() {
    return await apiClient.get('/Tier')
  },

  // NodoPartida endpoints
  async getNodosPartida(partidaId) {
    return await apiClient.get(`/NodoPartida/partida/${partidaId}`)
  },

  async getNodoPartida(id) {
    return await apiClient.get(`/NodoPartida/${id}`)
  },

  async getTropasPorNodo(nodoPartidaId) {
    return await apiClient.get(`/Tropa/nodo/${nodoPartidaId}`)
  },

  // MovimientoTropa endpoints
  async getMovimientosPartida(partidaId) {
    return await apiClient.get(`/MovimientoTropa/partida/${partidaId}`)
  }
}