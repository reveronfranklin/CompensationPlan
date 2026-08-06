/*
  Base: MOOREVE
  Compatibilidad: SQL Server 2008
  Copia inmutable del detalle temporal utilizado por cada cierre.
*/
IF OBJECT_ID(N'dbo.PCTemporalCierreHistorico', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PCTemporalCierreHistorico
    (
        IdCopia BIGINT IDENTITY(1,1) NOT NULL,
        IdPeriodo INT NOT NULL,
        ExecutionId UNIQUEIDENTIFIER NOT NULL,
        IdTemporalOrigen NVARCHAR(50) NOT NULL,
        FechaCopia DATETIME NOT NULL
            CONSTRAINT DF_PCTemporalCierreHistorico_FechaCopia DEFAULT (GETDATE()),
        UsuarioCierre NVARCHAR(50) NULL,
        FichaResuelta NVARCHAR(50) NOT NULL,
        ConceptoNominaResuelto NVARCHAR(10) NOT NULL,
        IdCliente NVARCHAR(10) NULL,
        Transaccion NVARCHAR(2) NOT NULL,
        Documento NUMERIC(18,0) NOT NULL,
        Linea SMALLINT NOT NULL,
        IdVendedor NVARCHAR(4) NULL,
        Orden BIGINT NULL,
        Producto NVARCHAR(12) NULL,
        MontoReal NUMERIC(18,2) NULL,
        BsComision NUMERIC(18,2) NULL,
        PorcFlat NUMERIC(18,2) NULL,
        ComisionRangoCumplimientoCuotaGeneral NUMERIC(18,2) NULL,
        PorcRangoCumplimientoCuotaGeneral NUMERIC(18,2) NULL,
        PorcCantidadCuotasCumplidas NUMERIC(18,2) NULL,
        ComisionCantidadCuotasCumplidas NUMERIC(18,2) NULL,
        CantidadCuotasCumplidas INT NULL,
        TotalVentasMes DECIMAL(18,2) NULL,
        TotalCuotaMes DECIMAL(18,2) NULL,
        PeriodoDesde NVARCHAR(10) NULL,
        PeriodoHasta NVARCHAR(10) NULL,
        IdTipoPago INT NULL,
        FechaRegistro DATETIME NULL,
        FechaCreacion DATETIME NULL,
        DescripcionTipoPago NVARCHAR(50) NULL,
        MontoString NVARCHAR(20) NULL,
        OrdenString NVARCHAR(10) NULL,
        DocumentoString NVARCHAR(10) NULL,
        MontoRealString NVARCHAR(20) NULL,
        ComisionCompensatorioComisionFlat NUMERIC(18,2) NULL,
        PorcCompensatorioComisionFlat NUMERIC(18,2) NULL,
        FactorComisionFlat NUMERIC(18,5) NULL,
        ComisionCompensatorioCumplimientoCuotaGeneral NUMERIC(18,2) NULL,
        PorcCompensatorioCumplimientoCuotaGeneral NUMERIC(18,2) NULL,
        FactorCumplimientoCuotaGeneral NUMERIC(18,5) NULL,
        ComisionCompensatorioCantidadCuotasCumplidas NUMERIC(18,2) NULL,
        PorcCompensatorioCantidadCuotasCumplidas NUMERIC(18,2) NULL,
        FactorCantidadCuotasCumplidas NUMERIC(18,5) NULL,
        AfectaBeneficio INT NULL,
        Porcentaje NUMERIC(18,2) NULL,
        ComisionPlusSobrePrecio NUMERIC(18,2) NULL,
        FactorPlusSobrePrecio NUMERIC(18,2) NULL,
        PorcentajePlusSobrePrecio NUMERIC(18,2) NULL,
        Concesion NUMERIC(18,2) NULL,
        FechaOrden DATETIME NULL,
        Sobreprecio NUMERIC(18,2) NULL,
        MontoRecibo NUMERIC(18,2) NULL,
        CondicionDePago NVARCHAR(50) NULL,
        CONSTRAINT PK_PCTemporalCierreHistorico PRIMARY KEY CLUSTERED (IdCopia),
        CONSTRAINT UQ_PCTemporalCierreHistorico_Origen
            UNIQUE (IdPeriodo, ExecutionId, IdTemporalOrigen)
    );

    CREATE NONCLUSTERED INDEX IX_PCTemporalCierreHistorico_PeriodoVendedor
        ON dbo.PCTemporalCierreHistorico (IdPeriodo, IdVendedor);

    CREATE NONCLUSTERED INDEX IX_PCTemporalCierreHistorico_Documento
        ON dbo.PCTemporalCierreHistorico (IdPeriodo, Documento, Linea);
END;
GO
