<template>
  <div class="game-board">
    <div class="game-header">
      <h2>Partida #{{ partida.id }} - {{ estadoTexto }}</h2>
      <div class="header-actions">
        <button @click="mostrarAyuda = true" class="btn-help">❓ Ayuda</button>
        <button @click="$emit('salir')" class="btn-secondary">Salir de la Partida</button>
      </div>
    </div>

    <!-- Componente de ayuda -->
    <GameHelp :show="mostrarAyuda" @close="mostrarAyuda = false" />

    <!-- Información de jugadores -->
    <div class="players-info">
      <div 
        v-for="jugador in partida.jugadores" 
        :key="jugador.id" 
        class="player-card"
        :class="{ 'current-player': jugador.usuarioId === currentUserId }"
      >
        <div class="player-name">
          {{ jugador.usuario?.nombreUsuario || 'Jugador' }}
          <span v-if="jugador.usuarioId === currentUserId" class="badge">TÚ</span>
        </div>
        <div class="player-stats">
          <span class="stat">💰 {{ jugador.bitcoins }} bitcoins</span>
          <span class="stat">🏰 {{ contarNodos(jugador.id) }} nodos</span>
        </div>
      </div>
    </div>

    <!-- Canvas del mapa -->
    <div class="map-container">
      <canvas 
        ref="mapCanvas" 
        @click="handleCanvasClick"
        @mousemove="handleCanvasMouseMove"
        width="800" 
        height="600"
      ></canvas>
    </div>

    <!-- Panel de control -->
    <div class="control-panel" v-if="nodoSeleccionado">
      <h3>Nodo: {{ nodoSeleccionado.nodo.posicionX }}, {{ nodoSeleccionado.nodo.posicionY }}</h3>
      
      <div class="nodo-info">
        <p><strong>Tipo:</strong> {{ obtenerTipoNodo(nodoSeleccionado.nodo.tipo) }}</p>
        <p><strong>Controlador:</strong> {{ obtenerNombreControlador(nodoSeleccionado) }}</p>
        <p><strong>Genera:</strong> {{ nodoSeleccionado.nodo.bitcoinsGenerados }} bitcoins/turno</p>
      </div>

      <!-- Tropas en el nodo -->
      <div class="tropas-section" v-if="tropasNodo.length > 0">
        <h4>Tropas en este nodo:</h4>
        <div class="tropas-list">
          <div v-for="tropa in tropasNodo" :key="tropa.id" class="tropa-item">
            {{ obtenerIconoTropa(tropa.tipo) }} x{{ tropa.cantidad }}
          </div>
        </div>
      </div>

      <!-- Acciones si controlas el nodo -->
      <div class="acciones-nodo" v-if="controlaJugador(nodoSeleccionado)">
        <h4>Acciones:</h4>
        
        <!-- Crear tropas -->
        <div class="accion-crear">
          <h5>Crear Tropas</h5>
          <div class="tipo-tropa-selector">
            <button 
              v-for="tipo in [1, 2, 3]" 
              :key="tipo"
              @click="tipoTropaSeleccionado = tipo"
              :class="{ active: tipoTropaSeleccionado === tipo }"
              class="btn-tropa"
            >
              {{ obtenerIconoTropa(tipo) }}
            </button>
          </div>
          <div class="cantidad-input">
            <input 
              v-model.number="cantidadTropas" 
              type="number" 
              min="1" 
              placeholder="Cantidad"
            >
            <button @click="crearTropas" class="btn-primary">
              Crear ({{ cantidadTropas }} bitcoins)
            </button>
          </div>
        </div>

        <!-- Enviar tropas -->
        <div class="accion-enviar" v-if="tropasNodo.length > 0">
          <h5>Enviar Tropas</h5>
          <p class="info-text">Selecciona un nodo destino en el mapa</p>
          <div v-if="nodoDestino" class="destino-info">
            <p><strong>Destino:</strong> {{ nodoDestino.nodo.posicionX }}, {{ nodoDestino.nodo.posicionY }}</p>
            <div class="tipo-tropa-selector">
              <button 
                v-for="tropa in tropasNodo" 
                :key="tropa.id"
                @click="tropaSeleccionada = tropa"
                :class="{ active: tropaSeleccionada?.id === tropa.id }"
                class="btn-tropa"
              >
                {{ obtenerIconoTropa(tropa.tipo) }} x{{ tropa.cantidad }}
              </button>
            </div>
            <div class="cantidad-input" v-if="tropaSeleccionada">
              <input 
                v-model.number="cantidadEnviar" 
                type="number" 
                min="1" 
                :max="tropaSeleccionada.cantidad"
                placeholder="Cantidad"
              >
              <button @click="enviarTropas" class="btn-primary">Enviar</button>
              <button @click="cancelarEnvio" class="btn-secondary">Cancelar</button>
            </div>
          </div>
          <button v-else @click="modoEnvio = true" class="btn-secondary">
            Seleccionar Destino
          </button>
        </div>
      </div>
    </div>

    <!-- Movimientos activos -->
    <div class="movimientos-panel" v-if="movimientos.length > 0">
      <h4>Movimientos en curso:</h4>
      <div class="movimientos-list">
        <div v-for="mov in movimientos" :key="mov.id" class="movimiento-item">
          <span>{{ obtenerIconoTropa(mov.tropa.tipo) }} x{{ mov.tropa.cantidad }}</span>
          <span>→</span>
          <span>{{ mov.nodoDestino.posicionX }},{{ mov.nodoDestino.posicionY }}</span>
          <span class="tiempo">{{ calcularTiempoRestante(mov) }}</span>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { ref, onMounted, onUnmounted, watch, computed } from 'vue'
import apiService from '../services/apiService.js'
import GameHelp from './GameHelp.vue'

export default {
  name: 'GameBoard',
  components: {
    GameHelp
  },
  props: {
    partida: {
      type: Object,
      required: true
    },
    currentUserId: {
      type: Number,
      required: true
    }
  },
  emits: ['actualizar', 'salir', 'mensaje'],
  setup(props, { emit }) {
    const mapCanvas = ref(null)
    const nodosPartida = ref([])
    const nodoSeleccionado = ref(null)
    const tropasNodo = ref([])
    const movimientos = ref([])
    const updateInterval = ref(null)

    // Controles de tropas
    const tipoTropaSeleccionado = ref(1)
    const cantidadTropas = ref(1)
    const mostrarAyuda = ref(false)
    const modoEnvio = ref(false)
    const nodoDestino = ref(null)
    const tropaSeleccionada = ref(null)
    const cantidadEnviar = ref(1)

    const estadoTexto = computed(() => {
      switch (props.partida.estado) {
        case 0: return 'Esperando'
        case 1: return 'En Curso'
        case 2: return 'Finalizada'
        default: return 'Desconocido'
      }
    })

    const cargarDatosPartida = async () => {
      try {
        // Cargar nodos de la partida
        const nodosRes = await apiService.getNodosPartida(props.partida.id)
        nodosPartida.value = nodosRes.data
        console.log('Nodos cargados:', nodosPartida.value)

        // Cargar movimientos activos
        const movRes = await apiService.getMovimientosPartida(props.partida.id)
        movimientos.value = movRes.data.filter(m => m.estado === 0) // Solo en tránsito

        // Redibujar mapa
        dibujarMapa()
      } catch (error) {
        console.error('Error cargando datos:', error)
        emit('mensaje', 'Error cargando datos: ' + error.message, 'error')
      }
    }

    const dibujarMapa = () => {
      if (!mapCanvas.value) {
        console.log('Canvas no disponible')
        return
      }
      
      const ctx = mapCanvas.value.getContext('2d')
      ctx.clearRect(0, 0, 800, 600)

      if (nodosPartida.value.length === 0) {
        console.log('No hay nodos para dibujar')
        return
      }

      console.log('Dibujando', nodosPartida.value.length, 'nodos')

      // Calcular escala del mapa dinámicamente
      const maxX = Math.max(...nodosPartida.value.map(n => n.nodo.posicionX))
      const maxY = Math.max(...nodosPartida.value.map(n => n.nodo.posicionY))
      const scaleX = 700 / (maxX + 1)
      const scaleY = 500 / (maxY + 1)
      const scale = Math.min(scaleX, scaleY, 100) // Máximo 100px entre nodos
      const offsetX = 50
      const offsetY = 50

      // Dibujar conexiones entre nodos cercanos
      ctx.strokeStyle = '#333'
      ctx.lineWidth = 2
      nodosPartida.value.forEach(nodo1 => {
        nodosPartida.value.forEach(nodo2 => {
          if (nodo1.id >= nodo2.id) return
          const dx = Math.abs(nodo1.nodo.posicionX - nodo2.nodo.posicionX)
          const dy = Math.abs(nodo1.nodo.posicionY - nodo2.nodo.posicionY)
          // Solo conectar nodos adyacentes
          if (dx + dy === 1 || (dx === 1 && dy === 1)) {
            const x1 = nodo1.nodo.posicionX * scale + offsetX
            const y1 = nodo1.nodo.posicionY * scale + offsetY
            const x2 = nodo2.nodo.posicionX * scale + offsetX
            const y2 = nodo2.nodo.posicionY * scale + offsetY
            
            ctx.beginPath()
            ctx.moveTo(x1, y1)
            ctx.lineTo(x2, y2)
            ctx.stroke()
          }
        })
      })

      // Dibujar nodos
      nodosPartida.value.forEach(nodo => {
        const x = nodo.nodo.posicionX * scale + offsetX
        const y = nodo.nodo.posicionY * scale + offsetY

        // Color según controlador
        let color = '#888' // Neutral
        if (nodo.controladorId) {
          const jugador = props.partida.jugadores.find(j => j.id === nodo.controladorId)
          if (jugador) {
            color = jugador.usuarioId === props.currentUserId ? '#4CAF50' : '#f44336'
          }
        }

        // Dibujar círculo del nodo
        ctx.beginPath()
        ctx.arc(x, y, 20, 0, 2 * Math.PI)
        ctx.fillStyle = color
        ctx.fill()
        ctx.strokeStyle = nodoSeleccionado.value?.id === nodo.id ? '#FFD700' : '#000'
        ctx.lineWidth = nodoSeleccionado.value?.id === nodo.id ? 3 : 1
        ctx.stroke()

        // Dibujar tipo de nodo
        ctx.fillStyle = '#fff'
        ctx.font = '12px Arial'
        ctx.textAlign = 'center'
        ctx.textBaseline = 'middle'
        const tipoIcono = nodo.nodo.tipo === 0 ? '🏠' : '⬤'
        ctx.fillText(tipoIcono, x, y)

        // Dibujar cantidad de bitcoins generados
        ctx.fillStyle = '#FFD700'
        ctx.font = 'bold 10px Arial'
        ctx.fillText(`+${nodo.nodo.bitcoinsGenerados}`, x, y - 30)

        // Dibujar coordenadas (para debugging)
        ctx.fillStyle = '#666'
        ctx.font = '8px Arial'
        ctx.fillText(`(${nodo.nodo.posicionX},${nodo.nodo.posicionY})`, x, y + 35)
      })

      // Dibujar movimientos
      movimientos.value.forEach(mov => {
        const origen = nodosPartida.value.find(n => n.nodoId === mov.nodoOrigenId)
        const destino = nodosPartida.value.find(n => n.nodoId === mov.nodoDestinoId)
        
        if (origen && destino) {
          const x1 = origen.nodo.posicionX * scale + offsetX
          const y1 = origen.nodo.posicionY * scale + offsetY
          const x2 = destino.nodo.posicionX * scale + offsetX
          const y2 = destino.nodo.posicionY * scale + offsetY

          // Dibujar línea de movimiento
          ctx.strokeStyle = '#FFA500'
          ctx.lineWidth = 2
          ctx.setLineDash([5, 5])
          ctx.beginPath()
          ctx.moveTo(x1, y1)
          ctx.lineTo(x2, y2)
          ctx.stroke()
          ctx.setLineDash([])

          // Calcular posición interpolada según el tiempo
          const progreso = calcularProgreso(mov)
          const x = x1 + (x2 - x1) * progreso
          const y = y1 + (y2 - y1) * progreso

          // Dibujar flecha de movimiento
          ctx.beginPath()
          ctx.arc(x, y, 10, 0, 2 * Math.PI)
          ctx.fillStyle = '#FFA500'
          ctx.fill()
          ctx.strokeStyle = '#000'
          ctx.lineWidth = 2
          ctx.stroke()

          // Dibujar cantidad de tropas
          ctx.fillStyle = '#fff'
          ctx.font = 'bold 12px Arial'
          ctx.textAlign = 'center'
          ctx.textBaseline = 'middle'
          ctx.fillText(obtenerIconoTropa(mov.tropa.tipo), x, y)
        }
      })

      // Guardar scale para uso en clicks
      mapCanvas.value.dataset.scale = scale
      mapCanvas.value.dataset.offsetX = offsetX
      mapCanvas.value.dataset.offsetY = offsetY
    }

    const handleCanvasClick = (event) => {
      const rect = mapCanvas.value.getBoundingClientRect()
      const clickX = event.clientX - rect.left
      const clickY = event.clientY - rect.top

      // Obtener escala del canvas
      const scale = parseFloat(mapCanvas.value.dataset.scale) || 80
      const offsetX = parseFloat(mapCanvas.value.dataset.offsetX) || 50
      const offsetY = parseFloat(mapCanvas.value.dataset.offsetY) || 50

      // Buscar nodo clickeado
      for (const nodo of nodosPartida.value) {
        const x = nodo.nodo.posicionX * scale + offsetX
        const y = nodo.nodo.posicionY * scale + offsetY
        const distance = Math.sqrt((clickX - x) ** 2 + (clickY - y) ** 2)

        if (distance <= 20) {
          if (modoEnvio.value && nodo.id !== nodoSeleccionado.value?.id) {
            // Seleccionar como destino
            nodoDestino.value = nodo
            modoEnvio.value = false
          } else {
            // Seleccionar nodo
            seleccionarNodo(nodo)
          }
          break
        }
      }
    }

    const handleCanvasMouseMove = (event) => {
      // Aquí podrías implementar un hover effect
    }

    const seleccionarNodo = async (nodo) => {
      nodoSeleccionado.value = nodo
      nodoDestino.value = null
      tropaSeleccionada.value = null
      
      // Cargar tropas del nodo
      try {
        const res = await apiService.getTropasPorNodo(nodo.id)
        tropasNodo.value = res.data
      } catch (error) {
        tropasNodo.value = []
      }
      
      dibujarMapa()
    }

    const controlaJugador = (nodo) => {
      if (!nodo.controladorId) return false
      const jugador = props.partida.jugadores.find(j => j.id === nodo.controladorId)
      return jugador?.usuarioId === props.currentUserId
    }

    const contarNodos = (jugadorId) => {
      return nodosPartida.value.filter(n => n.controladorId === jugadorId).length
    }

    const crearTropas = async () => {
      if (!nodoSeleccionado.value || cantidadTropas.value < 1) return
      
      try {
        await apiService.crearTropas(
          props.partida.id,
          props.currentUserId,
          nodoSeleccionado.value.nodoId,
          tipoTropaSeleccionado.value,
          cantidadTropas.value
        )
        
        emit('mensaje', `Tropas creadas: ${cantidadTropas.value}x ${obtenerIconoTropa(tipoTropaSeleccionado.value)}`, 'success')
        emit('actualizar')
        await cargarDatosPartida()
        await seleccionarNodo(nodoSeleccionado.value)
      } catch (error) {
        emit('mensaje', 'Error creando tropas: ' + error.message, 'error')
      }
    }

    const enviarTropas = async () => {
      if (!nodoSeleccionado.value || !nodoDestino.value || !tropaSeleccionada.value) return
      if (cantidadEnviar.value < 1 || cantidadEnviar.value > tropaSeleccionada.value.cantidad) return
      
      try {
        await apiService.enviarTropas(
          props.partida.id,
          props.currentUserId,
          nodoSeleccionado.value.nodoId,
          nodoDestino.value.nodoId,
          tropaSeleccionada.value.tipo,
          cantidadEnviar.value
        )
        
        emit('mensaje', `Tropas enviadas: ${cantidadEnviar.value}x ${obtenerIconoTropa(tropaSeleccionada.value.tipo)}`, 'success')
        cancelarEnvio()
        await cargarDatosPartida()
        await seleccionarNodo(nodoSeleccionado.value)
      } catch (error) {
        emit('mensaje', 'Error enviando tropas: ' + error.message, 'error')
      }
    }

    const cancelarEnvio = () => {
      nodoDestino.value = null
      tropaSeleccionada.value = null
      modoEnvio.value = false
      dibujarMapa()
    }

    const obtenerTipoNodo = (tipo) => {
      switch (tipo) {
        case 0: return 'Base'
        case 1: return 'Neutral'
        case 2: return 'Conquistable'
        default: return 'Desconocido'
      }
    }

    const obtenerNombreControlador = (nodo) => {
      if (!nodo.controladorId) return 'Neutral'
      const jugador = props.partida.jugadores.find(j => j.id === nodo.controladorId)
      return jugador?.usuario?.nombreUsuario || 'Desconocido'
    }

    const obtenerIconoTropa = (tipo) => {
      switch (tipo) {
        case 1: return '▲' // Triángulo
        case 2: return '■' // Cuadrado
        case 3: return '●' // Círculo
        default: return '?'
      }
    }

    const calcularProgreso = (movimiento) => {
      const inicio = new Date(movimiento.fechaInicio).getTime()
      const llegada = new Date(movimiento.fechaLlegada).getTime()
      const ahora = Date.now()
      
      const total = llegada - inicio
      const transcurrido = ahora - inicio
      
      return Math.min(Math.max(transcurrido / total, 0), 1)
    }

    const calcularTiempoRestante = (movimiento) => {
      const llegada = new Date(movimiento.fechaLlegada).getTime()
      const ahora = Date.now()
      const restante = Math.max(0, llegada - ahora)
      
      const segundos = Math.floor(restante / 1000)
      return `${segundos}s`
    }

    const iniciarActualizacionAutomatica = () => {
      updateInterval.value = setInterval(async () => {
        await cargarDatosPartida()
        emit('actualizar')
      }, 3000) // Actualizar cada 3 segundos
    }

    const detenerActualizacionAutomatica = () => {
      if (updateInterval.value) {
        clearInterval(updateInterval.value)
        updateInterval.value = null
      }
    }

    watch(() => props.partida, () => {
      cargarDatosPartida()
    }, { deep: true })

    onMounted(() => {
      cargarDatosPartida()
      iniciarActualizacionAutomatica()
    })

    onUnmounted(() => {
      detenerActualizacionAutomatica()
    })

    return {
      mapCanvas,
      nodosPartida,
      nodoSeleccionado,
      tropasNodo,
      movimientos,
      tipoTropaSeleccionado,
      cantidadTropas,
      modoEnvio,
      nodoDestino,
      tropaSeleccionada,
      mostrarAyuda,
      cantidadEnviar,
      estadoTexto,
      handleCanvasClick,
      handleCanvasMouseMove,
      seleccionarNodo,
      controlaJugador,
      contarNodos,
      crearTropas,
      enviarTropas,
      cancelarEnvio,
      obtenerTipoNodo,
      obtenerNombreControlador,
      obtenerIconoTropa,
      calcularTiempoRestante
    }
  }
}
</script>

<style scoped>
.game-board {
  padding: 20px;
  max-width: 1400px;
  margin: 0 auto;
}

.game-header {
  display: flex;
  justify-content: space-between;
 

.header-actions {
  display: flex;
  gap: 10px;
}

.btn-help {
  padding: 10px 20px;
  background: #FFA500;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-weight: bold;
  transition: background 0.3s;
}

.btn-help:hover {
  background: #FF8C00;
} align-items: center;
  margin-bottom: 20px;
}

.players-info {
  display: flex;
  gap: 20px;
  margin-bottom: 20px;
}

.player-card {
  flex: 1;
  padding: 15px;
  background: #2d2d2d;
  border-radius: 8px;
  border: 2px solid transparent;
}

.player-card.current-player {
  border-color: #4CAF50;
}

.player-name {
  font-size: 18px;
  font-weight: bold;
  margin-bottom: 10px;
}

.badge {
  background: #4CAF50;
  padding: 2px 8px;
  border-radius: 4px;
  font-size: 12px;
  margin-left: 8px;
}

.player-stats {
  display: flex;
  gap: 15px;
}

.stat {
  font-size: 14px;
}

.map-container {
  background: #1a1a1a;
  border: 2px solid #444;
  border-radius: 8px;
  padding: 20px;
  margin-bottom: 20px;
  display: flex;
  justify-content: center;
}

canvas {
  cursor: pointer;
  background: #1a1a1a;
  border-radius: 4px;
  border: 1px solid #333;
}

.control-panel {
  background: #2d2d2d;
  padding: 20px;
  border-radius: 8px;
  margin-bottom: 20px;
}

.nodo-info {
  margin: 15px 0;
  padding: 10px;
  background: #1a1a1a;
  border-radius: 4px;
}

.tropas-section {
  margin: 15px 0;
}

.tropas-list {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
}

.tropa-item {
  padding: 8px 15px;
  background: #1a1a1a;
  border-radius: 4px;
  font-size: 16px;
}

.acciones-nodo {
  margin-top: 20px;
}

.accion-crear, .accion-enviar {
  margin: 15px 0;
  padding: 15px;
  background: #1a1a1a;
  border-radius: 4px;
}

.tipo-tropa-selector {
  display: flex;
  gap: 10px;
  margin: 10px 0;
}

.btn-tropa {
  padding: 10px 20px;
  background: #444;
  border: 2px solid #666;
  border-radius: 4px;
  color: white;
  cursor: pointer;
  font-size: 20px;
  transition: all 0.3s;
}

.btn-tropa:hover {
  background: #555;
}

.btn-tropa.active {
  background: #4CAF50;
  border-color: #4CAF50;
}

.cantidad-input {
  display: flex;
  gap: 10px;
  margin: 10px 0;
}

.cantidad-input input {
  flex: 1;
  padding: 10px;
  background: #0a0a0a;
  border: 1px solid #444;
  border-radius: 4px;
  color: white;
}

.info-text {
  color: #888;
  font-style: italic;
  margin: 10px 0;
}

.destino-info {
  padding: 10px;
  background: #0a0a0a;
  border-radius: 4px;
  margin: 10px 0;
}

.movimientos-panel {
  background: #2d2d2d;
  padding: 20px;
  border-radius: 8px;
}

.movimientos-list {
  display: flex;
  flex-direction: column;
  gap: 10px;
  margin-top: 10px;
}

.movimiento-item {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 10px;
  background: #1a1a1a;
  border-radius: 4px;
}

.tiempo {
  margin-left: auto;
  color: #FFA500;
  font-weight: bold;
}

.btn-primary {
  padding: 10px 20px;
  background: #4CAF50;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-weight: bold;
  transition: background 0.3s;
}

.btn-primary:hover {
  background: #45a049;
}

.btn-primary:disabled {
  background: #666;
  cursor: not-allowed;
}

.btn-secondary {
  padding: 10px 20px;
  background: #666;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  transition: background 0.3s;
}

.btn-secondary:hover {
  background: #777;
}
</style>
