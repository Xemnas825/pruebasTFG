<template>
  <div id="app">
    <header class="header">
      <h1>Game TFG - API Test</h1>
      <div v-if="usuario" class="user-info">
        Bienvenido, {{ usuario.nombreUsuario }}
      </div>
    </header>

    <main class="main">
      <div v-if="!usuario" class="auth-section">
        <div class="auth-tabs">
          <button @click="authMode = 'login'" :class="{ active: authMode === 'login' }">Login</button>
          <button @click="authMode = 'register'" :class="{ active: authMode === 'register' }">Registro</button>
        </div>

        <form @submit.prevent="authMode === 'login' ? login() : register()" class="auth-form">
          <input v-if="authMode === 'register'" v-model="form.nombreUsuario" placeholder="Nombre de usuario" required>
          <input v-model="form.email" type="email" placeholder="Email" required>
          <input v-model="form.password" type="password" placeholder="Contraseña" required>
          <button type="submit" class="btn-primary">{{ authMode === 'login' ? 'Iniciar Sesión' : 'Registrarse' }}</button>
        </form>
      </div>

      <div v-else class="game-section">
        <div class="game-tabs">
          <button @click="activeTab = 'matchmaking'" :class="{ active: activeTab === 'matchmaking' }">Matchmaking</button>
          <button @click="activeTab = 'partidas'" :class="{ active: activeTab === 'partidas' }">Partidas</button>
          <button @click="activeTab = 'mapas'" :class="{ active: activeTab === 'mapas' }">Mapas</button>
        </div>

        <div v-if="activeTab === 'matchmaking'" class="tab-content">
          <h2>Buscar Partida</h2>
          <div class="matchmaking-controls">
            <select v-model="selectedMapaId">
              <option v-for="mapa in mapas" :key="mapa.id" :value="mapa.id">{{ mapa.nombre }}</option>
            </select>
            <button @click="buscarPartida" class="btn-primary" :disabled="buscandoPartida">
              {{ buscandoPartida ? 'Buscando...' : 'Buscar Partida' }}
            </button>
          </div>
          
          <div v-if="partidaActual" class="partida-info">
            <div v-if="partidaActual.estado === 0">
              <h3>Partida Encontrada</h3>
              <p>Estado: {{ obtenerTextoEstado(partidaActual.estado) }}</p>
              <p>Jugadores: {{ partidaActual.jugadores?.length || 0 }}/2</p>
              <button @click="actualizarEstadoPartida" class="btn-secondary">Actualizar Estado</button>
              <p class="info-text">Esperando a que se una otro jugador...</p>
            </div>
            
            <!-- Vista del juego cuando está en curso -->
            <GameBoard 
              v-if="partidaActual.estado === 1" 
              :partida="partidaActual"
              :currentUserId="usuario.id"
              @actualizar="actualizarEstadoPartida"
              @salir="salirPartida"
              @mensaje="mostrarMensaje"
            />
          </div>
        </div>

        <div v-if="activeTab === 'partidas'" class="tab-content">
          <h2>Partidas Disponibles</h2>
          <button @click="cargarPartidas" class="btn-secondary">Actualizar</button>
          <div class="partidas-list">
            <div v-for="partida in partidas" :key="partida.id" class="partida-card">
              <h4>Partida #{{ partida.id }}</h4>
              <p>Estado: {{ obtenerTextoEstado(partida.estado) }}</p>
              <p>Jugadores: {{ partida.jugadores?.length || 0 }}/2</p>
              <button @click="unirsePartida(partida.id)" class="btn-primary">Unirse</button>
            </div>
          </div>
        </div>

        <div v-if="activeTab === 'mapas'" class="tab-content">
          <h2>Mapas Disponibles</h2>
          <div class="mapas-list">
            <div v-for="mapa in mapas" :key="mapa.id" class="mapa-card">
              <h4>{{ mapa.nombre }}</h4>
              <p>Tamaño: {{ mapa.ancho }}x{{ mapa.alto }}</p>
              <p>Nodos: {{ mapa.nodos?.length || 0 }}</p>
            </div>
          </div>
        </div>
      </div>
    </main>

    <div v-if="mensaje" class="mensaje" :class="mensaje.tipo">
      {{ mensaje.texto }}
    </div>
  </div>
</template>

<script>
import { ref, onMounted, onUnmounted } from 'vue'
import apiService from './services/apiService.js'
import GameBoard from './components/GameBoard.vue'

export default {
  name: 'App',
  components: {
    GameBoard
  },
  setup() {
    const usuario = ref(null)
    const authMode = ref('login')
    const activeTab = ref('matchmaking')
    const mensaje = ref(null)
    
    const form = ref({
      nombreUsuario: '',
      email: '',
      password: ''
    })

    const mapas = ref([])
    const partidas = ref([])
    const partidaActual = ref(null)
    const selectedMapaId = ref(1)
    const buscandoPartida = ref(false)
    const pollingInterval = ref(null)

    const mostrarMensaje = (texto, tipo = 'info') => {
      mensaje.value = { texto, tipo }
      setTimeout(() => mensaje.value = null, 3000)
    }

    const login = async () => {
      try {
        const response = await apiService.login(form.value.email, form.value.password)
        usuario.value = response.data
        mostrarMensaje('Login exitoso', 'success')
        await cargarMapas()
      } catch (error) {
        mostrarMensaje('Error en login: ' + error.message, 'error')
      }
    }

    const register = async () => {
      try {
        const response = await apiService.register(form.value.nombreUsuario, form.value.email, form.value.password)
        usuario.value = response.data
        mostrarMensaje('Registro exitoso', 'success')
        await cargarMapas()
      } catch (error) {
        mostrarMensaje('Error en registro: ' + error.message, 'error')
      }
    }

    const cargarMapas = async () => {
      try {
        const response = await apiService.getMapas()
        mapas.value = response.data
        if (mapas.value.length > 0) {
          selectedMapaId.value = mapas.value[0].id
        }
      } catch (error) {
        mostrarMensaje('Error cargando mapas: ' + error.message, 'error')
      }
    }

    const cargarPartidas = async () => {
      try {
        const response = await apiService.getPartidasDisponibles()
        partidas.value = response.data
      } catch (error) {
        mostrarMensaje('Error cargando partidas: ' + error.message, 'error')
      }
    }

    const buscarPartida = async () => {
      if (!usuario.value) return
      
      buscandoPartida.value = true
      try {
        const response = await apiService.buscarPartida(usuario.value.id, selectedMapaId.value)
        partidaActual.value = response.data
        mostrarMensaje('Partida encontrada/creada', 'success')
        
        // Si la partida está esperando, iniciar polling
        if (partidaActual.value.estado === 0) { // 0 = Esperando
          iniciarPolling()
        }
      } catch (error) {
        mostrarMensaje('Error buscando partida: ' + error.message, 'error')
      } finally {
        buscandoPartida.value = false
      }
    }

    const unirsePartida = async (partidaId) => {
      if (!usuario.value) return
      
      try {
        await apiService.unirsePartida(partidaId, usuario.value.id)
        mostrarMensaje('Te has unido a la partida', 'success')
        await cargarPartidas()
      } catch (error) {
        mostrarMensaje('Error uniéndose a partida: ' + error.message, 'error')
      }
    }

    const actualizarEstadoPartida = async () => {
      if (!partidaActual.value) return
      
      try {
        const response = await apiService.getEstadoPartida(partidaActual.value.id)
        partidaActual.value = response.data
        mostrarMensaje('Estado actualizado', 'info')
        
        // Si la partida ya no está esperando, detener polling
        if (partidaActual.value.estado !== 0 && pollingInterval.value) {
          detenerPolling()
        }
      } catch (error) {
        mostrarMensaje('Error actualizando estado: ' + error.message, 'error')
      }
    }

    const iniciarPolling = () => {
      if (pollingInterval.value) return // Ya está activo
      
      pollingInterval.value = setInterval(async () => {
        await actualizarEstadoPartida()
      }, 2000) // Verificar cada 2 segundos
    }

    const detenerPolling = () => {
      if (pollingInterval.value) {
        clearInterval(pollingInterval.value)
        pollingInterval.value = null
      }
    }

    const salirPartida = () => {
      partidaActual.value = null
      detenerPolling()
      mostrarMensaje('Has salido de la partida', 'info')
    }

    const obtenerTextoEstado = (estado) => {
      switch (estado) {
        case 0: return 'Esperando'
        case 1: return 'En Curso'
        case 2: return 'Finalizada'
        default: return 'Desconocido'
      }
    }

    onMounted(() => {
      // Cargar datos iniciales si es necesario
    })

    onUnmounted(() => {
      detenerPolling()
    })

    return {
      usuario,
      authMode,
      activeTab,
      mensaje,
      form,
      mapas,
      partidas,
      partidaActual,
      selectedMapaId,
      salirPartida,
      buscandoPartida,
      login,
      register,
      cargarMapas,
      cargarPartidas,
      buscarPartida,
      unirsePartida,
      actualizarEstadoPartida,
      iniciarPolling,
      detenerPolling,
      obtenerTextoEstado
    }
  }
}
</script>