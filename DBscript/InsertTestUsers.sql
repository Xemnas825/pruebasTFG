-- Insertar usuarios de prueba
USE GameTFG;
GO

-- Usuario 1
INSERT INTO Usuarios (NombreUsuario, Email, PasswordHash, TierId) VALUES 
('jugador1', 'test@test.com', '$2a$11$example.hash.for.password123', 1);

-- Usuario 2  
INSERT INTO Usuarios (NombreUsuario, Email, PasswordHash, TierId) VALUES 
('jugador2', 'test2@test.com', '$2a$11$example.hash.for.password456', 1);

GO

PRINT 'Usuarios de prueba creados.';
PRINT 'Login: test@test.com / 123456';
PRINT 'Login: test2@test.com / 123456';