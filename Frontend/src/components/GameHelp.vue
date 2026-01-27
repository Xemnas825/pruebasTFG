<template>
  <div class="help-overlay" v-if="show" @click.self="$emit('close')">
    <div class="help-modal">
      <div class="help-header">
        <h2>🎮 Cómo Jugar</h2>
        <button @click="$emit('close')" class="close-btn">✕</button>
      </div>
      
      <div class="help-content">
        <section>
          <h3>🎯 Objetivo</h3>
          <p>Conquistar todos los nodos del mapa o eliminar a tu oponente.</p>
        </section>

        <section>
          <h3>🗺️ Mapa</h3>
          <ul>
            <li><span class="color-box green"></span> <strong>Tus Nodos</strong> - Los nodos que controlas</li>
            <li><span class="color-box red"></span> <strong>Nodos Enemigos</strong> - Controlados por tu oponente</li>
            <li><span class="color-box gray"></span> <strong>Nodos Neutrales</strong> - Sin controlar</li>
            <li><span class="gold">💰</span> <strong>Bitcoins</strong> - Recursos que genera cada nodo por turno</li>
          </ul>
        </section>

        <section>
          <h3>⚔️ Tropas</h3>
          <div class="tropas-info">
            <div class="tropa-tipo">
              <span class="tropa-icon">▲</span>
              <strong>Triángulo</strong>
              <p>Costo: 1 bitcoin</p>
            </div>
            <div class="tropa-tipo">
              <span class="tropa-icon">■</span>
              <strong>Cuadrado</strong>
              <p>Costo: 1 bitcoin</p>
            </div>
            <div class="tropa-tipo">
              <span class="tropa-icon">●</span>
              <strong>Círculo</strong>
              <p>Costo: 1 bitcoin</p>
            </div>
          </div>
        </section>

        <section>
          <h3>📋 Acciones</h3>
          <ol>
            <li><strong>Seleccionar Nodo:</strong> Haz clic en uno de tus nodos (verde)</li>
            <li><strong>Crear Tropas:</strong> Elige tipo y cantidad, luego clic en "Crear"</li>
            <li><strong>Enviar Tropas:</strong>
              <ul>
                <li>Selecciona "Seleccionar Destino"</li>
                <li>Haz clic en el nodo destino en el mapa</li>
                <li>Elige el tipo de tropa y cantidad</li>
                <li>Haz clic en "Enviar"</li>
              </ul>
            </li>
          </ol>
        </section>

        <section>
          <h3>💡 Consejos</h3>
          <ul>
            <li>Los nodos generan bitcoins automáticamente cada turno</li>
            <li>Controla más nodos para generar más recursos</li>
            <li>Las tropas tardan tiempo en llegar a su destino</li>
            <li>Defiende tus nodos más importantes</li>
            <li>Planifica tus ataques con anticipación</li>
          </ul>
        </section>

        <section>
          <h3>🎨 Controles</h3>
          <ul>
            <li><strong>Clic en nodo:</strong> Seleccionar/Ver información</li>
            <li><strong>Panel derecho:</strong> Acciones disponibles para el nodo seleccionado</li>
            <li><strong>Movimientos activos:</strong> Muestra tropas en tránsito</li>
          </ul>
        </section>
      </div>

      <div class="help-footer">
        <button @click="$emit('close')" class="btn-primary">Entendido</button>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'GameHelp',
  props: {
    show: {
      type: Boolean,
      default: false
    }
  },
  emits: ['close']
}
</script>

<style scoped>
.help-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.8);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 2000;
  padding: 20px;
}

.help-modal {
  background: #1a1a1a;
  border-radius: 12px;
  max-width: 700px;
  width: 100%;
  max-height: 90vh;
  overflow-y: auto;
  box-shadow: 0 10px 40px rgba(0, 0, 0, 0.5);
}

.help-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 20px;
  border-bottom: 2px solid #333;
}

.help-header h2 {
  color: #4CAF50;
  margin: 0;
}

.close-btn {
  background: none;
  border: none;
  color: #999;
  font-size: 24px;
  cursor: pointer;
  padding: 0;
  width: 30px;
  height: 30px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 4px;
  transition: all 0.3s;
}

.close-btn:hover {
  background: #333;
  color: #fff;
}

.help-content {
  padding: 20px;
}

.help-content section {
  margin-bottom: 25px;
}

.help-content h3 {
  color: #4CAF50;
  margin-bottom: 10px;
  font-size: 18px;
}

.help-content p {
  color: #ccc;
  margin-bottom: 10px;
  line-height: 1.6;
}

.help-content ul, .help-content ol {
  color: #ccc;
  padding-left: 20px;
}

.help-content li {
  margin-bottom: 8px;
  line-height: 1.6;
}

.help-content ul ul {
  margin-top: 5px;
}

.color-box {
  display: inline-block;
  width: 16px;
  height: 16px;
  border-radius: 3px;
  margin-right: 8px;
  vertical-align: middle;
}

.color-box.green {
  background: #4CAF50;
}

.color-box.red {
  background: #f44336;
}

.color-box.gray {
  background: #888;
}

.gold {
  color: #FFD700;
}

.tropas-info {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 15px;
  margin-top: 10px;
}

.tropa-tipo {
  background: #0a0a0a;
  padding: 15px;
  border-radius: 8px;
  text-align: center;
}

.tropa-icon {
  display: block;
  font-size: 32px;
  margin-bottom: 10px;
}

.tropa-tipo strong {
  display: block;
  color: #4CAF50;
  margin-bottom: 5px;
}

.tropa-tipo p {
  font-size: 12px;
  color: #888;
  margin: 0;
}

.help-footer {
  padding: 20px;
  border-top: 2px solid #333;
  display: flex;
  justify-content: center;
}

.btn-primary {
  padding: 12px 40px;
  background: #4CAF50;
  color: white;
  border: none;
  border-radius: 6px;
  font-size: 16px;
  cursor: pointer;
  font-weight: bold;
  transition: background 0.3s;
}

.btn-primary:hover {
  background: #45a049;
}

/* Scrollbar personalizado */
.help-modal::-webkit-scrollbar {
  width: 8px;
}

.help-modal::-webkit-scrollbar-track {
  background: #0a0a0a;
}

.help-modal::-webkit-scrollbar-thumb {
  background: #444;
  border-radius: 4px;
}

.help-modal::-webkit-scrollbar-thumb:hover {
  background: #555;
}

@media (max-width: 768px) {
  .help-modal {
    max-height: 95vh;
  }

  .tropas-info {
    grid-template-columns: 1fr;
  }
}
</style>
