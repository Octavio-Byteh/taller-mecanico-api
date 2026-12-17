/* =============================================================
   Taller Mecánico - Esquema de la base de datos
   SQL Server 2016 o superior. Se puede ejecutar varias veces:
   borra las tablas existentes y las vuelve a crear.
   ============================================================= */

IF DB_ID('TallerMecanico') IS NULL
    CREATE DATABASE TallerMecanico;
GO

USE TallerMecanico;
GO

DROP TABLE IF EXISTS dbo.DetallesOrden;
DROP TABLE IF EXISTS dbo.OrdenesServicio;
DROP TABLE IF EXISTS dbo.Vehiculos;
DROP TABLE IF EXISTS dbo.Clientes;
GO

CREATE TABLE dbo.Clientes
(
    Id             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Clientes PRIMARY KEY,
    Nombre         NVARCHAR(120)     NOT NULL,
    Telefono       NVARCHAR(20)      NOT NULL,
    Email          NVARCHAR(150)     NULL,
    FechaRegistro  DATETIME2(0)      NOT NULL CONSTRAINT DF_Clientes_FechaRegistro DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.Vehiculos
(
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Vehiculos PRIMARY KEY,
    ClienteId    INT               NOT NULL CONSTRAINT FK_Vehiculos_Clientes REFERENCES dbo.Clientes (Id),
    Marca        NVARCHAR(50)      NOT NULL,
    Modelo       NVARCHAR(50)      NOT NULL,
    Anio         INT               NOT NULL CONSTRAINT CK_Vehiculos_Anio CHECK (Anio BETWEEN 1950 AND 2100),
    Placas       NVARCHAR(15)      NOT NULL CONSTRAINT UQ_Vehiculos_Placas UNIQUE,
    Vin          NVARCHAR(17)      NULL,
    Kilometraje  INT               NOT NULL CONSTRAINT DF_Vehiculos_Kilometraje DEFAULT 0
                                            CONSTRAINT CK_Vehiculos_Kilometraje CHECK (Kilometraje >= 0)
);

CREATE INDEX IX_Vehiculos_ClienteId ON dbo.Vehiculos (ClienteId);

CREATE TABLE dbo.OrdenesServicio
(
    Id                  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrdenesServicio PRIMARY KEY,
    VehiculoId          INT               NOT NULL CONSTRAINT FK_OrdenesServicio_Vehiculos REFERENCES dbo.Vehiculos (Id),
    FechaIngreso        DATETIME2(0)      NOT NULL,
    FechaEntrega        DATETIME2(0)      NULL,
    Estado              NVARCHAR(20)      NOT NULL
        CONSTRAINT CK_OrdenesServicio_Estado CHECK (Estado IN
            ('Recibida', 'EnDiagnostico', 'EnReparacion', 'Terminada', 'Entregada', 'Cancelada')),
    DescripcionFalla    NVARCHAR(500)     NOT NULL,
    Diagnostico         NVARCHAR(1000)    NULL,
    KilometrajeIngreso  INT               NOT NULL,
    CONSTRAINT CK_OrdenesServicio_Fechas CHECK (FechaEntrega IS NULL OR FechaEntrega >= FechaIngreso)
);

-- Historial por vehículo (consulta más frecuente del taller)
CREATE INDEX IX_OrdenesServicio_VehiculoId_FechaIngreso
    ON dbo.OrdenesServicio (VehiculoId, FechaIngreso DESC);

-- Reporte de ingresos: filtra por estado y rango de fechas de entrega
CREATE INDEX IX_OrdenesServicio_Estado_FechaEntrega
    ON dbo.OrdenesServicio (Estado, FechaEntrega)
    INCLUDE (Id);

CREATE TABLE dbo.DetallesOrden
(
    Id               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DetallesOrden PRIMARY KEY,
    OrdenServicioId  INT               NOT NULL
        CONSTRAINT FK_DetallesOrden_OrdenesServicio REFERENCES dbo.OrdenesServicio (Id) ON DELETE CASCADE,
    Tipo             NVARCHAR(20)      NOT NULL
        CONSTRAINT CK_DetallesOrden_Tipo CHECK (Tipo IN ('ManoDeObra', 'Refaccion')),
    Descripcion      NVARCHAR(200)     NOT NULL,
    Cantidad         DECIMAL(10,2)     NOT NULL CONSTRAINT CK_DetallesOrden_Cantidad CHECK (Cantidad > 0),
    PrecioUnitario   DECIMAL(12,2)     NOT NULL CONSTRAINT CK_DetallesOrden_Precio CHECK (PrecioUnitario >= 0)
);

CREATE INDEX IX_DetallesOrden_OrdenServicioId
    ON dbo.DetallesOrden (OrdenServicioId)
    INCLUDE (Cantidad, PrecioUnitario);
GO
