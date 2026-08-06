/* Base MOOREVE / SQL Server 2008. */
IF OBJECT_ID(N'dbo.PCProcesoCierreLog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PCProcesoCierreLog
    (
        Id BIGINT IDENTITY(1,1) NOT NULL,
        IdProceso INT NOT NULL,
        IdPeriodo INT NULL,
        ExecutionId UNIQUEIDENTIFIER NOT NULL,
        UsuarioCierre NVARCHAR(50) NULL,
        Estado NVARCHAR(20) NOT NULL,
        Etapa NVARCHAR(50) NULL,
        Mensaje NVARCHAR(4000) NULL,
        RegistrosTemporal INT NULL,
        RegistrosCopia INT NULL,
        RegistrosHistorico INT NULL,
        MontoTemporal NUMERIC(38,2) NULL,
        MontoCopia NUMERIC(38,2) NULL,
        MontoHistorico NUMERIC(38,2) NULL,
        FechaInicio DATETIME NOT NULL
            CONSTRAINT DF_PCProcesoCierreLog_FechaInicio DEFAULT (GETDATE()),
        FechaFin DATETIME NULL,
        CONSTRAINT PK_PCProcesoCierreLog PRIMARY KEY CLUSTERED (Id)
    );

    CREATE UNIQUE NONCLUSTERED INDEX UX_PCProcesoCierreLog_ExecutionId
        ON dbo.PCProcesoCierreLog (ExecutionId);

    CREATE NONCLUSTERED INDEX IX_PCProcesoCierreLog_Periodo
        ON dbo.PCProcesoCierreLog (IdPeriodo, Estado);
END;
GO
