/*
  Adaptador de compatibilidad para binarios legacy.
  El cierre real se ejecuta de forma atomica en sp_CompensationPlan_CloseLegacyPeriod.
  Base MOOREVE / SQL Server 2008.
*/
IF OBJECT_ID(N'dbo.PCPaseTemporalHistorico', N'P') IS NULL
    EXEC(N'CREATE PROCEDURE dbo.PCPaseTemporalHistorico AS SET NOCOUNT ON;');
GO

ALTER PROCEDURE dbo.PCPaseTemporalHistorico
    @pase NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IdProceso INT;
    DECLARE @UsuarioCierre NVARCHAR(50);
    DECLARE @ExecutionId UNIQUEIDENTIFIER;
    DECLARE @Message NVARCHAR(4000);

    SELECT TOP 1
        @IdProceso = Id,
        @UsuarioCierre = ISNULL(NULLIF(LTRIM(RTRIM(UsuarioRegistro)), N''), N'SYSTEM')
    FROM dbo.PCProceso
    WHERE ISNULL(PeriodoCerrado, 0) = 0
      AND (ISNULL(Accion, 0) = 2 OR ISNULL(Iniciado, 0) = 1)
    ORDER BY Id;

    IF @IdProceso IS NULL
    BEGIN
        RAISERROR(N'No existe un proceso pendiente de cierre.', 16, 1);
        RETURN;
    END;

    SET @ExecutionId = NEWID();

    EXEC dbo.sp_CompensationPlan_CloseLegacyPeriod
        @IdProceso = @IdProceso,
        @UsuarioCierre = @UsuarioCierre,
        @ExecutionId = @ExecutionId,
        @Message = @Message OUTPUT;

    IF ISNULL(@Message, N'') <> N'Success'
        RAISERROR(@Message, 16, 1);
END;
GO
