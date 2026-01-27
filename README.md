# pruebasTFG

Juego web de estrategia multijugador - Backend .NET + Frontend Vue.js

## Descripción del Juego

Juego de estrategia por turnos donde:
- Los jugadores controlan nodos en un mapa
- Los nodos generan bitcoins que se usan para crear tropas
- Hay 3 tipos de tropas: Triángulo (▲), Cuadrado (■) y Círculo (●)
- Se envían tropas entre nodos para conquistar territorio
- El objetivo es conquistar todos los nodos del oponente

## Requisitos

- .NET 8.0 SDK
- Node.js 16+ y npm
- SQL Server (o ajustar la conexión en appsettings.json)

## Configuración

### 1. Base de Datos

```bash
# Ejecutar los scripts SQL en orden:
# 1. DBscript/createSQL.sql - Crea las tablas
# 2. DBscript/InsertTestUsers.sql - Inserta usuarios de prueba
```

### 2. Backend (GameAPI)

```bash
cd GameAPI

# Restaurar dependencias
dotnet restore

# Ejecutar la API
dotnet run
```

La API estará disponible en: `http://localhost:5000`

### 3. Frontend

```bash
cd Frontend

# Instalar dependencias
npm install

# Ejecutar en modo desarrollo
npm run dev
```

El frontend estará disponible en: `http://localhost:5173`

## Cómo Jugar

1. **Registro/Login**: Crea una cuenta o inicia sesión
2. **Matchmaking**: Selecciona un mapa y busca partida
3. **Espera**: Cuando se una otro jugador, la partida iniciará automáticamente
4. **Juego**:
   - Haz clic en tus nodos (verde) para ver las tropas
   - Crea tropas gastando bitcoins
   - Selecciona un nodo destino para enviar tropas
   - Conquista nodos neutrales y del enemigo
5. **Victoria**: Controla todos los nodos para ganar

## Estructura del Proyecto

```
pruebasTFG/
├── GameAPI/              # Backend .NET 8
│   ├── Controllers/      # Endpoints de la API
│   ├── Services/         # Lógica de negocio
│   ├── Models/          # Modelos de datos
│   ├── DTOs/            # Data Transfer Objects
│   └── Data/            # Contexto de base de datos
├── Frontend/            # Frontend Vue.js
│   └── src/
│       ├── components/  # Componentes Vue
│       ├── services/    # Cliente API
│       └── styles/      # Estilos SCSS
└── DBscript/           # Scripts de base de datos
```

## Endpoints Principales

- `POST /api/Usuario/registro` - Registrar usuario
- `POST /api/Usuario/login` - Iniciar sesión
- `POST /api/Matchmaking/buscar` - Buscar partida
- `GET /api/Partida/{id}/estado` - Estado de partida
- `POST /api/Tropa/crear` - Crear tropas
- `POST /api/Tropa/enviar` - Enviar tropas
- `GET /api/NodoPartida/partida/{id}` - Nodos de la partida

## Tecnologías Utilizadas

**Backend:**
- ASP.NET Core 8.0
- Entity Framework Core
- SignalR (para actualizaciones en tiempo real)
- SQL Server

**Frontend:**
- Vue.js 3 (Composition API)
- Vite
- Axios
- SCSS
- Canvas API (para visualización del mapa)

## Características

- ✅ Sistema de matchmaking automático
- ✅ Visualización de mapa en canvas
- ✅ Sistema de tropas y combate
- ✅ Generación de recursos (bitcoins)
- ✅ Movimientos de tropas en tiempo real
- ✅ Múltiples tipos de nodos (Base, Neutral, Conquistable)
- ✅ UI responsiva con tema oscuro

## Próximas Mejoras

- [ ] Implementar sistema de combate con SignalR
- [ ] Animaciones de movimientos de tropas
- [ ] Sistema de turnos
- [ ] Rankings y estadísticas
- [ ] Chat entre jugadores
- [ ] Más tipos de tropas y habilidades especiales

