-- Script de creación de base de datos para el juego TFG
-- Base de datos: GameTFG

USE master;
GO

-- Crear la base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'GameTFG')
BEGIN
    CREATE DATABASE GameTFG;
END
GO

USE GameTFG;
GO

-- Tabla Tiers (Sistema de clasificación)
CREATE TABLE Tiers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(30) NOT NULL,
    PuntosMinimos INT NOT NULL,
    PuntosMaximos INT NOT NULL
);

-- Tabla Usuarios
CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NombreUsuario NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FechaRegistro DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    TierId INT NOT NULL,
    FOREIGN KEY (TierId) REFERENCES Tiers(Id)
);

-- Tabla Mapas
CREATE TABLE Mapas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Ancho INT NOT NULL,
    Alto INT NOT NULL
);

-- Tabla Nodos
CREATE TABLE Nodos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PosicionX INT NOT NULL,
    PosicionY INT NOT NULL,
    Tipo INT NOT NULL, -- 0=Base, 1=Neutral, 2=Conquistable
    BitcoinsGenerados INT NOT NULL DEFAULT 1,
    MapaId INT NOT NULL,
    FOREIGN KEY (MapaId) REFERENCES Mapas(Id)
);

-- Tabla Partidas
CREATE TABLE Partidas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FechaInicio DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FechaFin DATETIME2 NULL,
    Estado INT NOT NULL DEFAULT 0, -- 0=Esperando, 1=EnCurso, 2=Finalizada
    GanadorId INT NULL,
    MapaId INT NOT NULL,
    FOREIGN KEY (GanadorId) REFERENCES Usuarios(Id),
    FOREIGN KEY (MapaId) REFERENCES Mapas(Id)
);

-- Tabla PartidaJugadores (Relación muchos a muchos entre Partidas y Usuarios)
CREATE TABLE PartidaJugadores (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PartidaId INT NOT NULL,
    UsuarioId INT NOT NULL,
    Bitcoins INT NOT NULL DEFAULT 10,
    Estado INT NOT NULL DEFAULT 0, -- 0=Activo, 1=Eliminado, 2=Ganador
    NodoBaseId INT NULL,
    FechaUnion DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (PartidaId) REFERENCES Partidas(Id),
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id)
);

-- Tabla NodoPartidas (Estado de nodos en partidas específicas)
CREATE TABLE NodoPartidas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PartidaId INT NOT NULL,
    NodoId INT NOT NULL,
    ControladorId INT NULL,
    FechaConquista DATETIME2 NULL,
    FOREIGN KEY (PartidaId) REFERENCES Partidas(Id),
    FOREIGN KEY (NodoId) REFERENCES Nodos(Id),
    FOREIGN KEY (ControladorId) REFERENCES PartidaJugadores(Id)
);

-- Tabla Tropas
CREATE TABLE Tropas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Tipo INT NOT NULL, -- 1=Triangulo, 2=Cuadrado, 3=Circulo
    Cantidad INT NOT NULL,
    CosteBitcoins INT NOT NULL DEFAULT 1,
    NodoPartidaId INT NOT NULL,
    FOREIGN KEY (NodoPartidaId) REFERENCES NodoPartidas(Id)
);

-- Tabla MovimientoTropas
CREATE TABLE MovimientoTropas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PartidaId INT NOT NULL,
    NodoOrigenId INT NOT NULL,
    NodoDestinoId INT NOT NULL,
    TropaId INT NOT NULL,
    FechaInicio DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FechaLlegada DATETIME2 NOT NULL,
    Estado INT NOT NULL DEFAULT 0, -- 0=EnTransito, 1=Completado, 2=Cancelado
    CombateId INT NULL,
    FOREIGN KEY (PartidaId) REFERENCES Partidas(Id),
    FOREIGN KEY (NodoOrigenId) REFERENCES Nodos(Id),
    FOREIGN KEY (NodoDestinoId) REFERENCES Nodos(Id),
    FOREIGN KEY (TropaId) REFERENCES Tropas(Id)
);

-- Tabla Combates
CREATE TABLE Combates (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PartidaId INT NOT NULL,
    NodoPartidaId INT NOT NULL,
    AtacanteId INT NOT NULL,
    DefensorId INT NULL,
    TropasAtacantes NVARCHAR(MAX) NOT NULL, -- JSON
    TropasDefensoras NVARCHAR(MAX) NOT NULL, -- JSON
    GanadorId INT NULL,
    ResultadoCombate NVARCHAR(MAX) NOT NULL, -- JSON
    FechaCombate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (PartidaId) REFERENCES Partidas(Id),
    FOREIGN KEY (NodoPartidaId) REFERENCES NodoPartidas(Id),
    FOREIGN KEY (AtacanteId) REFERENCES PartidaJugadores(Id),
    FOREIGN KEY (DefensorId) REFERENCES PartidaJugadores(Id),
    FOREIGN KEY (GanadorId) REFERENCES PartidaJugadores(Id)
);

-- Agregar FK de MovimientoTropas a Combates
ALTER TABLE MovimientoTropas 
ADD FOREIGN KEY (CombateId) REFERENCES Combates(Id);

-- Agregar FK de PartidaJugadores a NodoPartidas (para nodo base)
ALTER TABLE PartidaJugadores 
ADD FOREIGN KEY (NodoBaseId) REFERENCES NodoPartidas(Id);

-- Insertar datos iniciales
INSERT INTO Tiers (Nombre, PuntosMinimos, PuntosMaximos) VALUES
('Bronce', 0, 999),
('Plata', 1000, 1999),
('Oro', 2000, 2999),
('Platino', 3000, 3999),
('Diamante', 4000, 9999);

-- Insertar mapa básico de ejemplo
INSERT INTO Mapas (Nombre, Ancho, Alto) VALUES ('Mapa Básico', 5, 5);

-- Insertar nodos para el mapa básico (5x5)
DECLARE @MapaId INT = SCOPE_IDENTITY();

-- Nodos base (esquinas)
INSERT INTO Nodos (PosicionX, PosicionY, Tipo, BitcoinsGenerados, MapaId) VALUES 
(0, 0, 0, 2, @MapaId), -- Base jugador 1
(4, 4, 0, 2, @MapaId); -- Base jugador 2

-- Nodos conquistables
INSERT INTO Nodos (PosicionX, PosicionY, Tipo, BitcoinsGenerados, MapaId) VALUES 
(1, 1, 2, 1, @MapaId),
(2, 2, 2, 2, @MapaId), -- Nodo central más valioso
(3, 3, 2, 1, @MapaId),
(0, 2, 2, 1, @MapaId),
(2, 0, 2, 1, @MapaId),
(4, 2, 2, 1, @MapaId),
(2, 4, 2, 1, @MapaId);

-- Nodos neutrales
INSERT INTO Nodos (PosicionX, PosicionY, Tipo, BitcoinsGenerados, MapaId) VALUES 
(1, 0, 1, 0, @MapaId),
(0, 1, 1, 0, @MapaId),
(3, 0, 1, 0, @MapaId),
(4, 1, 1, 0, @MapaId),
(0, 3, 1, 0, @MapaId),
(1, 4, 1, 0, @MapaId),
(3, 4, 1, 0, @MapaId),
(4, 3, 1, 0, @MapaId);

GO

PRINT 'Base de datos GameTFG creada exitosamente con datos iniciales.';