/* =========================================================
   VetCare - Script de creación de la base de datos
   SQL Server 2019+ / SQL Server Express / LocalDB
   Tablas: Duenos (1) ---< Mascotas (N) ---< Consultas (N)
   ========================================================= */

IF DB_ID('VeterinariaDB') IS NULL
    CREATE DATABASE VeterinariaDB;
GO

USE VeterinariaDB;
GO

-- Se borran en orden inverso por las llaves foráneas
IF OBJECT_ID('dbo.Consultas', 'U') IS NOT NULL DROP TABLE dbo.Consultas;
IF OBJECT_ID('dbo.Mascotas',  'U') IS NOT NULL DROP TABLE dbo.Mascotas;
IF OBJECT_ID('dbo.Duenos',    'U') IS NOT NULL DROP TABLE dbo.Duenos;
GO

/* ---------- Tabla 1: Duenos ---------- */
CREATE TABLE dbo.Duenos
(
    IdDueno   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Duenos PRIMARY KEY,
    Nombre    NVARCHAR(100) NOT NULL,
    Telefono  CHAR(10)      NOT NULL,
    Email     NVARCHAR(100) NULL
);
GO

/* ---------- Tabla 2: Mascotas (FK -> Duenos) ---------- */
CREATE TABLE dbo.Mascotas
(
    IdMascota       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Mascotas PRIMARY KEY,
    IdDueno         INT           NOT NULL,
    Nombre          NVARCHAR(60)  NOT NULL,
    Especie         NVARCHAR(10)  NOT NULL,
    Raza            NVARCHAR(60)  NULL,
    FechaNacimiento DATE          NOT NULL,
    Peso            DECIMAL(5,2)  NOT NULL,
    Detalle         NVARCHAR(30)  NOT NULL,   -- dato propio de cada clase derivada
    CONSTRAINT FK_Mascotas_Duenos FOREIGN KEY (IdDueno)
        REFERENCES dbo.Duenos(IdDueno) ON DELETE CASCADE,
    CONSTRAINT CK_Mascotas_Especie CHECK (Especie IN ('Perro', 'Gato', 'Ave')),
    CONSTRAINT CK_Mascotas_Peso    CHECK (Peso > 0)
);
GO

/* ---------- Tabla 3: Consultas (FK -> Mascotas) ---------- */
CREATE TABLE dbo.Consultas
(
    IdConsulta  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Consultas PRIMARY KEY,
    IdMascota   INT            NOT NULL,
    Fecha       DATETIME2      NOT NULL CONSTRAINT DF_Consultas_Fecha DEFAULT SYSDATETIME(),
    Motivo      NVARCHAR(150)  NOT NULL,
    Diagnostico NVARCHAR(300)  NULL,
    Costo       DECIMAL(10,2)  NOT NULL,
    CONSTRAINT FK_Consultas_Mascotas FOREIGN KEY (IdMascota)
        REFERENCES dbo.Mascotas(IdMascota) ON DELETE CASCADE,
    CONSTRAINT CK_Consultas_Costo CHECK (Costo >= 0)
);
GO

/* ---------- Datos de ejemplo ---------- */
INSERT INTO dbo.Duenos (Nombre, Telefono, Email) VALUES
('María López Hernández', '2311234567', 'maria.lopez@correo.com'),
('Juan Pérez García',     '2317654321', 'juan.perez@correo.com'),
('Ana Torres Ruiz',       '2319876543', NULL),
('Carlos Méndez Silva',   '2315551234', 'carlos.mendez@correo.com');

INSERT INTO dbo.Mascotas (IdDueno, Nombre, Especie, Raza, FechaNacimiento, Peso, Detalle) VALUES
(1, 'Firulais', 'Perro', 'Labrador',        '2020-03-15', 28.50, 'Grande'),
(1, 'Michi',    'Gato',  'Siamés',          '2021-07-01',  4.20, 'Interior'),
(2, 'Rocky',    'Perro', 'Chihuahua',       '2019-11-20',  2.80, 'Chico'),
(2, 'Kiwi',     'Ave',   'Perico australiano','2023-01-10', 0.04, 'Vuela'),
(3, 'Luna',     'Gato',  'Mestizo',         '2022-05-05',  3.90, 'Exterior'),
(3, 'Max',      'Perro', 'Beagle',          '2018-09-30', 12.00, 'Mediano'),
(4, 'Paco',     'Ave',   'Loro cabeza amarilla','2015-04-12', 0.45, 'No vuela'),
(4, 'Nala',     'Perro', 'Pastor alemán',   '2021-12-24', 31.00, 'Grande');

INSERT INTO dbo.Consultas (IdMascota, Fecha, Motivo, Diagnostico, Costo) VALUES
(1, '2026-09-02 10:30', 'Vacuna anual',          'Sano, se aplicó vacuna múltiple', 420.00),
(1, '2026-10-15 16:00', 'Cojera pata trasera',   'Esguince leve, reposo 7 días',    420.00),
(2, '2026-09-20 12:00', 'Revisión general',      'Sin hallazgos',                   280.00),
(3, '2026-10-01 09:15', 'Limpieza dental',       'Sarro moderado',                  300.00),
(4, '2026-10-22 11:00', 'Plumas caídas',         'Muda normal de temporada',        380.00),
(5, '2026-11-03 17:45', 'Herida en oreja',       'Pelea con otro gato, se suturó',  330.00),
(6, '2026-11-10 13:30', 'Desparasitación',       'Tratamiento aplicado',            350.00),
(8, '2026-11-18 10:00', 'Control de peso',       'Peso adecuado',                   420.00);
GO

/* ---------- Consultas JOIN que usa la aplicación ---------- */

-- JOIN 1: Mascotas con su dueño y número de consultas (pantalla Mascotas)
SELECT m.IdMascota, m.Nombre, m.Especie, m.Raza, m.Detalle,
       d.Nombre AS Dueno, d.Telefono,
       COUNT(c.IdConsulta) AS TotalConsultas
FROM dbo.Mascotas m
INNER JOIN dbo.Duenos d   ON m.IdDueno   = d.IdDueno
LEFT  JOIN dbo.Consultas c ON c.IdMascota = m.IdMascota
GROUP BY m.IdMascota, m.Nombre, m.Especie, m.Raza, m.Detalle, d.Nombre, d.Telefono
ORDER BY m.Nombre;

-- JOIN 2: Historial de consultas con mascota y dueño (pantalla Reportes)
SELECT c.IdConsulta, c.Fecha, c.Motivo, c.Diagnostico, c.Costo,
       m.Nombre AS Mascota, m.Especie, d.Nombre AS Dueno
FROM dbo.Consultas c
INNER JOIN dbo.Mascotas m ON c.IdMascota = m.IdMascota
INNER JOIN dbo.Duenos d   ON m.IdDueno   = d.IdDueno
ORDER BY c.Fecha DESC;
GO
