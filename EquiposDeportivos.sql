CREATE DATABASE EquiposDeportivos;
GO
USE EquiposDeportivos;
GO

CREATE TABLE Jugador(
 Id BIGINT IDENTITY(1,1) PRIMARY KEY,
 Nombre VARCHAR(100) NOT NULL,
 NivelHabilidad INT NOT NULL CHECK (NivelHabilidad BETWEEN 1 AND 100),
 Posicion VARCHAR(50) NOT NULL,
 Cumpleano DATETIME DEFAULT GETDATE(),
 Habilitado BIT NOT NULL DEFAULT 1
);

GO
CREATE OR ALTER PROCEDURE SP_Jugadores_Listar
AS
BEGIN
	SELECT * FROM Jugador;
END;
GO

CREATE OR ALTER PROCEDURE SP_Jugador_Obtener_Por_Id
@Id Bigint
AS
BEGIN
	SELECT * FROM Jugador WHERE Id=@Id;
END;
GO

CREATE OR ALTER PROCEDURE SP_Jugador_Crear
@Nombre VARCHAR(100),
@NivelHabilidad INT,
@Posicion VARCHAR(50),
@Cumpleano DATETIME
AS
BEGIN
	INSERT INTO Jugador (Nombre, NivelHabilidad, Posicion, Cumpleano) VALUES (@Nombre, @NivelHabilidad, @Posicion, @Cumpleano);
END;
GO

CREATE OR ALTER PROCEDURE SP_Jugador_Editar
@Id BIGINT,
@Nombre VARCHAR(100),
@NivelHabilidad INT,
@Posicion VARCHAR(50),
@Cumpleano DATETIME
AS
BEGIN
	UPDATE Jugador SET Nombre=@Nombre, NivelHabilidad=@NivelHabilidad, Posicion=@Posicion, Cumpleano=@Cumpleano WHERE Id=@Id;
END;
GO

CREATE OR ALTER PROCEDURE SP_Jugador_Eliminar
@Id BIGINT
AS
BEGIN
	DELETE FROM Jugador WHERE Id=@Id;
END;
GO

INSERT INTO Jugador (Nombre, NivelHabilidad, Posicion, Cumpleano, Habilitado)
VALUES
('Karch Kiraly', 98, 'Outside Hitter', '19601103', 1),
('Giba', 96, 'Outside Hitter', '19761223', 1),
('Ivan Miljkovic', 95, 'Opposite', '19790913', 1),
('Sergio Santos', 97, 'Libero', '19751015', 1),
('Wilfredo Leon', 99, 'Outside Hitter', '19930731', 1),
('Earvin Ngapeth', 96, 'Outside Hitter', '19910212', 1),
('Maxim Mikhaylov', 97, 'Opposite', '19880319', 1),
('Bruno Rezende', 95, 'Setter', '19860702', 1),
('Matey Kaziyski', 94, 'Outside Hitter', '19840923', 1),
('Yuji Nishida', 93, 'Opposite', '20000130', 1);



SELECT * FROM Jugador;
TRUNCATE TABLE Jugador