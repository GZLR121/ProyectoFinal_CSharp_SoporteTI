-- ============================================================================
-- Script de Base de Datos: SoporteTIDB (Microsoft SQL Server / LocalDB)
-- Sistema: TechCore TI - Centro de Soporte Técnico Especializado
-- Autores: Gael Zair Limón Rodríguez, Sebastián Vázquez Hernández, Ervin Axel Rocha Mireles
-- ============================================================================

IF DB_ID(N'SoporteTIDB') IS NULL
BEGIN
    CREATE DATABASE [SoporteTIDB];
END
GO

USE [SoporteTIDB];
GO

-- 1. Tabla Clientes
IF OBJECT_ID(N'dbo.Clientes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Clientes (
        IdCliente INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Clientes PRIMARY KEY,
        NombreCompleto NVARCHAR(140) NOT NULL,
        Rfc NVARCHAR(13) NOT NULL CONSTRAINT UQ_Clientes_Rfc UNIQUE,
        Telefono NVARCHAR(25) NOT NULL,
        Correo NVARCHAR(120) NOT NULL,
        NivelMembresia NVARCHAR(30) NOT NULL CONSTRAINT DF_Clientes_Membresia DEFAULT (N'General'),
        FechaRegistro DATETIME2 NOT NULL CONSTRAINT DF_Clientes_FechaRegistro DEFAULT (SYSDATETIME()),
        Activo BIT NOT NULL CONSTRAINT DF_Clientes_Activo DEFAULT (1)
    );
END
GO

-- 2. Tabla EquiposComputo
IF OBJECT_ID(N'dbo.EquiposComputo', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EquiposComputo (
        IdEquipo INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EquiposComputo PRIMARY KEY,
        IdCliente INT NOT NULL,
        TipoEquipo NVARCHAR(50) NOT NULL,
        Marca NVARCHAR(60) NOT NULL,
        Modelo NVARCHAR(80) NOT NULL,
        NumeroSerie NVARCHAR(60) NOT NULL CONSTRAINT UQ_Equipos_NumeroSerie UNIQUE,
        Especificaciones NVARCHAR(250) NULL,
        Activo BIT NOT NULL CONSTRAINT DF_Equipos_Activo DEFAULT (1),
        CONSTRAINT FK_Equipos_Clientes FOREIGN KEY (IdCliente) REFERENCES dbo.Clientes(IdCliente)
    );
END
GO

-- 3. Tabla Tecnicos
IF OBJECT_ID(N'dbo.Tecnicos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tecnicos (
        IdTecnico INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tecnicos PRIMARY KEY,
        NombreCompleto NVARCHAR(120) NOT NULL,
        Especialidad NVARCHAR(100) NOT NULL,
        Correo NVARCHAR(120) NOT NULL CONSTRAINT UQ_Tecnicos_Correo UNIQUE,
        Activo BIT NOT NULL CONSTRAINT DF_Tecnicos_Activo DEFAULT (1)
    );
END
GO

-- 4. Tabla CatalogoInsumosServicios
IF OBJECT_ID(N'dbo.CatalogoInsumosServicios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CatalogoInsumosServicios (
        IdItem INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Catalogo PRIMARY KEY,
        CodigoSku NVARCHAR(30) NOT NULL CONSTRAINT UQ_Catalogo_Sku UNIQUE,
        Tipo NVARCHAR(25) NOT NULL CONSTRAINT CK_Catalogo_Tipo CHECK (Tipo IN (N'Servicio', N'Refaccion')),
        Nombre NVARCHAR(140) NOT NULL,
        Descripcion NVARCHAR(260) NULL,
        PrecioUnitario DECIMAL(12,2) NOT NULL CONSTRAINT CK_Catalogo_Precio CHECK (PrecioUnitario >= 0),
        Stock INT NOT NULL CONSTRAINT CK_Catalogo_Stock CHECK (Stock >= 0),
        StockMinimo INT NOT NULL CONSTRAINT DF_Catalogo_StockMin DEFAULT (3),
        Activo BIT NOT NULL CONSTRAINT DF_Catalogo_Activo DEFAULT (1)
    );
END
GO

-- 5. Tabla OrdenesServicio
IF OBJECT_ID(N'dbo.OrdenesServicio', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrdenesServicio (
        IdOrden INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrdenesServicio PRIMARY KEY,
        Folio NVARCHAR(30) NOT NULL CONSTRAINT UQ_Ordenes_Folio UNIQUE,
        IdCliente INT NOT NULL,
        IdEquipo INT NOT NULL,
        IdTecnico INT NOT NULL,
        TipoServicio NVARCHAR(30) NOT NULL CONSTRAINT CK_Ordenes_TipoServicio CHECK (TipoServicio IN (N'Estandar', N'UrgenteExpress', N'ConGarantia')),
        FechaHoraInicio DATETIME2 NOT NULL,
        FechaHoraFin DATETIME2 NOT NULL,
        Diagnostico NVARCHAR(400) NOT NULL,
        Estatus NVARCHAR(25) NOT NULL CONSTRAINT CK_Ordenes_Estatus CHECK (Estatus IN (N'Pendiente', N'EnProceso', N'Finalizada', N'Cancelada')),
        SubtotalManoObra DECIMAL(12,2) NOT NULL,
        SubtotalInsumos DECIMAL(12,2) NOT NULL,
        AjustePolimorfico DECIMAL(12,2) NOT NULL,
        DescuentoAplicado DECIMAL(12,2) NOT NULL,
        Impuesto DECIMAL(12,2) NOT NULL,
        Total DECIMAL(12,2) NOT NULL,
        FechaCreacion DATETIME2 NOT NULL CONSTRAINT DF_Ordenes_Creacion DEFAULT (SYSDATETIME()),
        CONSTRAINT FK_Ordenes_Clientes FOREIGN KEY (IdCliente) REFERENCES dbo.Clientes(IdCliente),
        CONSTRAINT FK_Ordenes_Equipos FOREIGN KEY (IdEquipo) REFERENCES dbo.EquiposComputo(IdEquipo),
        CONSTRAINT FK_Ordenes_Tecnicos FOREIGN KEY (IdTecnico) REFERENCES dbo.Tecnicos(IdTecnico),
        CONSTRAINT CK_Ordenes_Intervalo CHECK (FechaHoraFin > FechaHoraInicio)
    );
END
GO

-- 6. Tabla DetalleOrdenServicio
IF OBJECT_ID(N'dbo.DetalleOrdenServicio', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DetalleOrdenServicio (
        IdDetalle INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DetalleOrden PRIMARY KEY,
        IdOrden INT NOT NULL,
        IdItem INT NOT NULL,
        CodigoSku NVARCHAR(30) NOT NULL,
        TipoItem NVARCHAR(25) NOT NULL,
        NombreItem NVARCHAR(140) NOT NULL,
        Cantidad INT NOT NULL CONSTRAINT CK_Detalle_Cant CHECK (Cantidad > 0),
        PrecioUnitario DECIMAL(12,2) NOT NULL,
        SubtotalLinea DECIMAL(12,2) NOT NULL,
        CONSTRAINT FK_Detalle_Ordenes FOREIGN KEY (IdOrden) REFERENCES dbo.OrdenesServicio(IdOrden) ON DELETE CASCADE,
        CONSTRAINT FK_Detalle_Catalogo FOREIGN KEY (IdItem) REFERENCES dbo.CatalogoInsumosServicios(IdItem)
    );
END
GO

-- ============================================================================
-- Inserción de Datos Semilla (Solo si la tabla Clientes está vacía)
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Clientes)
BEGIN
    INSERT INTO dbo.Clientes (NombreCompleto, Rfc, Telefono, Correo, NivelMembresia) VALUES
    (N'Despacho Contable Morales & Asociados', N'DCM940215AB1', N'449-915-2201', N'sistemas@moralesfiscal.mx', N'CorporativoVip'),
    (N'Laura Patricia Gómez Villalpando', N'GOVL890612KL4', N'449-234-8890', N'laura.gomez@correo.mx', N'Frecuente'),
    (N'Arquitectura e Ingeniería del Centro S.A.', N'AIC010820PQ8', N'449-978-4410', N'ti@arquicentro.com', N'CorporativoVip'),
    (N'Carlos Eduardo Romo Saucedo', N'ROSC960304MN2', N'449-118-3345', N'cromo@hotmail.com', N'General'),
    (N'Clínica Dental Sonrisa Integral', N'CDS151109RT6', N'449-912-7760', N'recepcion@sonrisaintegral.mx', N'Frecuente'),
    (N'Fernanda Salazar Macías', N'SAMF000918DF3', N'449-455-1209', N'fer.salazar@uaa.mx', N'General'),
    (N'Distribuidora Logística del Bajío', N'DLB110425UV9', N'449-960-9012', N'soporte@logibajio.mx', N'CorporativoVip'),
    (N'Jorge Alberto Ríos Padilla', N'RIPJ921201GH5', N'449-302-6654', N'jrios@gmail.com', N'Frecuente');

    INSERT INTO dbo.EquiposComputo (IdCliente, TipoEquipo, Marca, Modelo, NumeroSerie, Especificaciones) VALUES
    (1, N'Laptop', N'Lenovo', N'ThinkPad T14 Gen 4', N'SN-TP14-8821A', N'Core i7 1365U, 16GB RAM, 512GB NVMe'),
    (1, N'Servidor', N'Dell', N'PowerEdge T150', N'SN-PE150-9910X', N'Xeon E-2314, 32GB ECC, RAID 1 2x2TB'),
    (2, N'Laptop', N'Apple', N'MacBook Pro 14 M3', N'SN-MBP14-4412M', N'Apple M3 Pro, 18GB RAM, 512GB SSD'),
    (3, N'Workstation', N'HP', N'Z2 G9 Tower', N'SN-HPZ2-7721W', N'Core i9 13900K, RTX A4000, 64GB RAM'),
    (3, N'Laptop', N'Asus', N'ROG Zephyrus G16', N'SN-ROG16-3309G', N'Ultra 9 185H, RTX 4070, 32GB RAM'),
    (4, N'Desktop', N'Custom', N'Ryzen 5 Workstation', N'SN-CUS5-1102D', N'Ryzen 5 5600G, 16GB DDR4, NVMe 1TB'),
    (5, N'All-in-One', N'Dell', N'Inspiron 27 7720', N'SN-IN27-6614A', N'Core i7 1355U, 16GB RAM, Táctil FHD'),
    (6, N'Laptop', N'Acer', N'Swift Go 14', N'SN-AC14-5590L', N'Core i5 1335U, 16GB LPDDR5, 512GB SSD'),
    (7, N'Impresora Red', N'Epson', N'EcoTank L6270', N'SN-EP62-2281P', N'Multifuncional Duplex Red Ethernet/WiFi'),
    (7, N'Laptop', N'Dell', N'Latitude 5540', N'SN-LAT55-9084D', N'Core i7, 16GB RAM, Windows 11 Pro'),
    (8, N'Desktop', N'Lenovo', N'IdeaCentre Gaming 5', N'SN-ICG5-7103K', N'Core i5 12400F, RTX 3060, 16GB RAM');

    INSERT INTO dbo.Tecnicos (NombreCompleto, Especialidad, Correo) VALUES
    (N'Ing. Gael Zair Limón Rodríguez', N'Microelectrónica, Diagnóstico y Servidores', N'glimon@techcoreti.mx'),
    (N'Ing. Sebastián Vázquez Hernández', N'Redes, Virtualización y Recuperación de Datos', N'svazquez@techcoreti.mx'),
    (N'Ing. Ervin Axel Rocha Mireles', N'Mantenimiento Preventivo, Workstations y macOS', N'erocha@techcoreti.mx'),
    (N'Téc. Mariana Delgado Esquivel', N'Sistemas Operativos, Respaldo y Periféricos', N'mdelgado@techcoreti.mx');

    INSERT INTO dbo.CatalogoInsumosServicios (CodigoSku, Tipo, Nombre, Descripcion, PrecioUnitario, Stock, StockMinimo) VALUES
    (N'SRV-DIAG', N'Servicio', N'Diagnóstico Técnico Avanzado', N'Revisión electrónica, pruebas de estrés y diagnóstico integral', 350.00, 999, 10),
    (N'SRV-MANT', N'Servicio', N'Mantenimiento Preventivo + Pasta Térmica', N'Limpieza ultrasónica, ventiladores y pasta térmica Arctic MX-6', 580.00, 999, 10),
    (N'SRV-SO', N'Servicio', N'Instalación SO + Drivers + Respaldo', N'Respaldo hasta 100GB, formateo limpio y paquetería base', 650.00, 999, 10),
    (N'SRV-REC', N'Servicio', N'Recuperación Lógica de Datos', N'Extracción forense de particiones dañadas hasta 500GB', 1450.00, 999, 5),
    (N'SRV-MIC', N'Servicio', N'Microsoldadura y Reballing en Tarjeta Madre', N'Reparación de pistas, puertos USB-C o etapa de carga', 1850.00, 999, 5),
    (N'SRV-RED', N'Servicio', N'Configuración de Red / Servidor NAS', N'Puesta a punto de VLAN, impresora de red y respaldo SMB', 920.00, 999, 5),
    (N'REF-NVME500', N'Refaccion', N'SSD NVMe M.2 Kingston 500GB PCIe 4.0', N'Unidad de estado sólido PCIe 4.0 lectura 3500 MB/s', 780.00, 14, 4),
    (N'REF-NVME1TB', N'Refaccion', N'SSD NVMe M.2 Samsung 1TB 980 Pro', N'Unidad NVMe alto rendimiento 7000 MB/s', 1650.00, 9, 3),
    (N'REF-RAM16D4', N'Refaccion', N'Memoria RAM DDR4 16GB 3200MHz SODIMM', N'Módulo para laptop DDR4 3200 MT/s', 690.00, 16, 4),
    (N'REF-RAM16D5', N'Refaccion', N'Memoria RAM DDR5 16GB 5600MHz SODIMM', N'Módulo laptop nueva generación DDR5', 1120.00, 10, 3),
    (N'REF-PASTA', N'Refaccion', N'Jeringa Pasta Térmica Arctic MX-6 4g', N'Compuesto térmico de alta conductividad sin metal', 195.00, 22, 5),
    (N'REF-BATT4', N'Refaccion', N'Batería Interna ThinkPad T14 Original', N'Batería Li-Ion 50Wh 4 celdas OEM', 1480.00, 5, 2),
    (N'REF-FUE650', N'Refaccion', N'Fuente de Poder ATX 650W 80+ Bronze', N'Fuente certificada protecciones OVP/SCP', 1180.00, 7, 2),
    (N'REF-PAN15', N'Refaccion', N'Panel Display Laptop 15.6 FHD IPS 30p', N'Pantalla antirreflejo Full HD 1920x1080', 1950.00, 4, 2),
    (N'REF-CADDY', N'Refaccion', N'Adaptador Caddy SATA 2.5 a USB 3.0', N'Carcasa externa aluminio SATA III', 240.00, 18, 5),
    (N'REF-COOL', N'Refaccion', N'Ventilador Disipador PWM 120mm', N'Ventilador silencioso rodamiento hidráulico', 260.00, 12, 4),
    (N'REF-UPS800', N'Refaccion', N'Regulador No-Break UPS 800VA/480W', N'Respaldo de energía 6 contactos AVR', 1590.00, 6, 2),
    (N'REF-RJ45', N'Refaccion', N'Kit 10 Conectores RJ45 Cat6 Blindados', N'Conector pasante profesional con capuchón', 120.00, 30, 8);

    DECLARE @hoy DATE = CAST(SYSDATETIME() AS DATE);
    DECLARE @ayer DATE = DATEADD(DAY, -1, @hoy);
    DECLARE @manana DATE = DATEADD(DAY, 1, @hoy);

    INSERT INTO dbo.OrdenesServicio
    (Folio, IdCliente, IdEquipo, IdTecnico, TipoServicio, FechaHoraInicio, FechaHoraFin, Diagnostico, Estatus, SubtotalManoObra, SubtotalInsumos, AjustePolimorfico, DescuentoAplicado, Impuesto, Total)
    VALUES
    (N'ORD-2026-0001', 1, 2, 1, N'UrgenteExpress', DATEADD(HOUR, 9, CAST(@hoy AS DATETIME2)), DATEADD(HOUR, 11, CAST(@hoy AS DATETIME2)), N'Falla en arreglo RAID y reemplazo preventivo de SSD en PowerEdge T150.', N'EnProceso', 1450.00, 3300.00, 362.50, 145.00, 794.80, 5762.30),
    (N'ORD-2026-0002', 2, 3, 3, N'Estandar', DATEADD(HOUR, 10, CAST(@hoy AS DATETIME2)), DATEADD(HOUR, 12, CAST(@hoy AS DATETIME2)), N'Sobrecalentamiento severo en MacBook Pro M3; mantenimiento y pasta térmica.', N'Pendiente', 580.00, 195.00, 0.00, 29.00, 119.36, 865.36),
    (N'ORD-2026-0003', 3, 4, 2, N'Estandar', DATEADD(HOUR, 12, CAST(@hoy AS DATETIME2)), DATEADD(HOUR, 14, CAST(@hoy AS DATETIME2)), N'Ampliación de 32GB RAM DDR5 e instalación de unidad NVMe secundaria.', N'Pendiente', 650.00, 3890.00, 0.00, 259.50, 684.88, 4965.38),
    (N'ORD-2026-0004', 5, 7, 4, N'ConGarantia', DATEADD(HOUR, 15, CAST(@hoy AS DATETIME2)), DATEADD(HOUR, 16, CAST(@hoy AS DATETIME2)), N'Revisión por garantía de sistema operativo y actualización de drivers táctiles.', N'EnProceso', 350.00, 0.00, -350.00, 0.00, 0.00, 0.00),
    (N'ORD-2026-0005', 4, 6, 1, N'Estandar', DATEADD(HOUR, 10, CAST(@ayer AS DATETIME2)), DATEADD(HOUR, 12, CAST(@ayer AS DATETIME2)), N'Equipo no daba video; reemplazo de fuente de poder 650W y pruebas de estabilidad.', N'Finalizada', 580.00, 1180.00, 0.00, 0.00, 281.60, 2041.60),
    (N'ORD-2026-0006', 7, 10, 2, N'UrgenteExpress', DATEADD(HOUR, 17, CAST(@ayer AS DATETIME2)), DATEADD(HOUR, 19, CAST(@ayer AS DATETIME2)), N'Cambio urgente de pantalla 15.6 FHD y SSD NVMe 500GB antes de cierre.', N'Finalizada', 650.00, 2730.00, 227.50, 65.00, 566.80, 4109.30),
    (N'ORD-2026-0007', 6, 8, 3, N'Estandar', DATEADD(HOUR, 11, CAST(@manana AS DATETIME2)), DATEADD(HOUR, 12, CAST(@manana AS DATETIME2)), N'Cancelada por cliente previo al ingreso a laboratorio.', N'Cancelada', 350.00, 0.00, 0.00, 0.00, 56.00, 406.00);

    INSERT INTO dbo.DetalleOrdenServicio (IdOrden, IdItem, CodigoSku, TipoItem, NombreItem, Cantidad, PrecioUnitario, SubtotalLinea) VALUES
    (1, 4, N'SRV-REC', N'Servicio', N'Recuperación Lógica de Datos', 1, 1450.00, 1450.00),
    (1, 8, N'REF-NVME1TB', N'Refaccion', N'SSD NVMe M.2 Samsung 1TB 980 Pro', 2, 1650.00, 3300.00),
    (2, 2, N'SRV-MANT', N'Servicio', N'Mantenimiento Preventivo + Pasta Térmica', 1, 580.00, 580.00),
    (2, 11, N'REF-PASTA', N'Refaccion', N'Jeringa Pasta Térmica Arctic MX-6 4g', 1, 195.00, 195.00),
    (3, 3, N'SRV-SO', N'Servicio', N'Instalación SO + Drivers + Respaldo', 1, 650.00, 650.00),
    (3, 10, N'REF-RAM16D5', N'Refaccion', N'Memoria RAM DDR5 16GB 5600MHz SODIMM', 2, 1120.00, 2240.00),
    (3, 8, N'REF-NVME1TB', N'Refaccion', N'SSD NVMe M.2 Samsung 1TB 980 Pro', 1, 1650.00, 1650.00),
    (4, 1, N'SRV-DIAG', N'Servicio', N'Diagnóstico Técnico Avanzado', 1, 350.00, 350.00),
    (5, 2, N'SRV-MANT', N'Servicio', N'Mantenimiento Preventivo + Pasta Térmica', 1, 580.00, 580.00),
    (5, 13, N'REF-FUE650', N'Refaccion', N'Fuente de Poder ATX 650W 80+ Bronze', 1, 1180.00, 1180.00),
    (6, 3, N'SRV-SO', N'Servicio', N'Instalación SO + Drivers + Respaldo', 1, 650.00, 650.00),
    (6, 14, N'REF-PAN15', N'Refaccion', N'Panel Display Laptop 15.6 FHD IPS 30p', 1, 1950.00, 1950.00),
    (6, 7, N'REF-NVME500', N'Refaccion', N'SSD NVMe M.2 Kingston 500GB PCIe 4.0', 1, 780.00, 780.00),
    (7, 1, N'SRV-DIAG', N'Servicio', N'Diagnóstico Técnico Avanzado', 1, 350.00, 350.00);
END
GO
