/*
  Base: MOOREVE
  Compatibilidad: SQL Server 2008
  Cierre atomico legacy: valida, copia, pasa, concilia, resume y limpia.
*/
IF OBJECT_ID(N'dbo.sp_CompensationPlan_CloseLegacyPeriod', N'P') IS NULL
    EXEC(N'CREATE PROCEDURE dbo.sp_CompensationPlan_CloseLegacyPeriod AS SET NOCOUNT ON;');
GO

ALTER PROCEDURE dbo.sp_CompensationPlan_CloseLegacyPeriod
    @IdProceso INT,
    @UsuarioCierre NVARCHAR(50),
    @ExecutionId UNIQUEIDENTIFIER,
    @Message NVARCHAR(4000) = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @IdPeriodo INT;
    DECLARE @RegistrosTemporal INT;
    DECLARE @RegistrosCopia INT;
    DECLARE @RegistrosHistorico INT;
    DECLARE @MontoTemporal NUMERIC(38,2);
    DECLARE @MontoCopia NUMERIC(38,2);
    DECLARE @MontoHistorico NUMERIC(38,2);
    DECLARE @MontoResumen NUMERIC(38,2);
    DECLARE @Error NVARCHAR(4000);

    SET @Message = N'';
    SET @UsuarioCierre = NULLIF(LTRIM(RTRIM(@UsuarioCierre)), N'');

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @IdPeriodo = IdPeriodo
        FROM dbo.PCProceso WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @IdProceso;

        IF @IdPeriodo IS NULL
            RAISERROR(N'No existe el proceso o no tiene IdPeriodo.', 16, 1);

        IF EXISTS
        (
            SELECT 1
            FROM dbo.PCProcesoCierreLog
            WHERE ExecutionId = @ExecutionId
        )
            RAISERROR(N'El identificador de ejecucion ya fue utilizado.', 16, 1);

        IF EXISTS
        (
            SELECT 1
            FROM dbo.PCProcesoCierreLog
            WHERE IdPeriodo = @IdPeriodo AND Estado = N'Completado'
        )
            RAISERROR(N'El periodo ya posee un cierre completado.', 16, 1);

        IF EXISTS (SELECT 1 FROM dbo.PCHistorico WHERE IdPeriodo = @IdPeriodo)
            RAISERROR(N'El periodo ya contiene movimientos historicos. Requiere conciliacion manual antes de reintentar.', 16, 1);

        SELECT
            @RegistrosTemporal = COUNT(*),
            @MontoTemporal = ISNULL(SUM(CONVERT(NUMERIC(38,2), ISNULL(BsComision, 0))), 0)
        FROM dbo.PCTemporal
        WHERE IdPeriodo = @IdPeriodo;

        IF ISNULL(@RegistrosTemporal, 0) = 0
            RAISERROR(N'No existen movimientos temporales para el periodo.', 16, 1);

        IF EXISTS (SELECT 1 FROM dbo.PCTemporal WHERE ISNULL(IdPeriodo, 0) <> @IdPeriodo)
            RAISERROR(N'PCTemporal contiene movimientos de otro periodo. El cierre fue cancelado.', 16, 1);

        IF EXISTS
        (
            SELECT 1
            FROM dbo.PCTemporal t
            LEFT JOIN dbo.PCVendedor v ON v.IdVendedor = t.IdVendedor
            WHERE t.IdPeriodo = @IdPeriodo
              AND NULLIF(LTRIM(RTRIM(v.Ficha)), N'') IS NULL
        )
            RAISERROR(N'Existen movimientos sin ficha de vendedor. El cierre fue cancelado.', 16, 1);

        IF EXISTS
        (
            SELECT 1
            FROM dbo.PCTemporal t
            LEFT JOIN dbo.PCTipoPago tp ON tp.Id = t.IdTipoPago
            WHERE t.IdPeriodo = @IdPeriodo
              AND
              (
                  tp.Id IS NULL
                  OR CASE WHEN ISNULL(t.BsComision, 0) > 0
                          THEN NULLIF(LTRIM(RTRIM(tp.ConceptoNominaPago)), N'')
                          ELSE NULLIF(LTRIM(RTRIM(tp.ConceptoNominaDescuento)), N'')
                     END IS NULL
              )
        )
            RAISERROR(N'Existen movimientos sin concepto de nomina. El cierre fue cancelado.', 16, 1);

        /* Conserva el enriquecimiento legacy antes de generar la copia inmutable. */
        UPDATE t
        SET CondicionDePago =
        (
            SELECT TOP 1
                (
                    SELECT DESCRIPCION
                    FROM maestros.dbo.WIVY003
                    WHERE codigo =
                    (
                        SELECT condicion
                        FROM dbo.WSMY501
                        WHERE Cotizacion = q.Cotizacion
                    )
                )
            FROM dbo.WSMY515 q
            WHERE q.Orden = t.Orden
        )
        FROM dbo.PCTemporal t
        WHERE t.IdPeriodo = @IdPeriodo
          AND t.CondicionDePago IS NULL;

        INSERT INTO dbo.PCProcesoCierreLog
        (
            IdProceso, IdPeriodo, ExecutionId, UsuarioCierre, Estado, Etapa,
            Mensaje, RegistrosTemporal, MontoTemporal
        )
        VALUES
        (
            @IdProceso, @IdPeriodo, @ExecutionId, @UsuarioCierre, N'EnProceso',
            N'CopiaTemporal', N'Inicio del cierre legacy.', @RegistrosTemporal, @MontoTemporal
        );
        INSERT INTO dbo.PCTemporalCierreHistorico
        (
            IdPeriodo, ExecutionId, IdTemporalOrigen, UsuarioCierre,
            FichaResuelta, ConceptoNominaResuelto,
            IdCliente, Transaccion, Documento, Linea, IdVendedor, Orden, Producto,
            MontoReal, BsComision, PorcFlat,
            ComisionRangoCumplimientoCuotaGeneral, PorcRangoCumplimientoCuotaGeneral,
            PorcCantidadCuotasCumplidas, ComisionCantidadCuotasCumplidas,
            CantidadCuotasCumplidas, TotalVentasMes, TotalCuotaMes,
            PeriodoDesde, PeriodoHasta, IdTipoPago, FechaRegistro, FechaCreacion,
            DescripcionTipoPago, MontoString, OrdenString, DocumentoString,
            MontoRealString, ComisionCompensatorioComisionFlat,
            PorcCompensatorioComisionFlat, FactorComisionFlat,
            ComisionCompensatorioCumplimientoCuotaGeneral,
            PorcCompensatorioCumplimientoCuotaGeneral, FactorCumplimientoCuotaGeneral,
            ComisionCompensatorioCantidadCuotasCumplidas,
            PorcCompensatorioCantidadCuotasCumplidas, FactorCantidadCuotasCumplidas,
            AfectaBeneficio, Porcentaje, ComisionPlusSobrePrecio,
            FactorPlusSobrePrecio, PorcentajePlusSobrePrecio, Concesion,
            FechaOrden, Sobreprecio, MontoRecibo, CondicionDePago
        )
        SELECT
            @IdPeriodo, @ExecutionId, t.Id, @UsuarioCierre,
            LTRIM(RTRIM(v.Ficha)),
            CASE WHEN ISNULL(t.BsComision, 0) > 0
                 THEN LTRIM(RTRIM(tp.ConceptoNominaPago))
                 ELSE LTRIM(RTRIM(tp.ConceptoNominaDescuento)) END,
            t.IdCliente, t.Transaccion, t.Documento, t.Linea, t.IdVendedor,
            t.Orden, t.Producto, t.MontoReal, t.BsComision, t.PorcFlat,
            t.ComisionRangoCumplimientoCuotaGeneral,
            t.PorcRangoCumplimientoCuotaGeneral,
            t.PorcCantidadCuotasCumplidas, t.ComisionCantidadCuotasCumplidas,
            t.CantidadCuotasCumplidas, t.TotalVentasMes, t.TotalCuotaMes,
            t.PeriodoDesde, t.PeriodoHasta, t.IdTipoPago, t.FechaRegistro, t.FechaCreacion,
            t.DescripcionTipoPago, t.MontoString, t.OrdenString,
            t.DocumentoString, t.MontoRealString,
            t.ComisionCompensatorioComisionFlat, t.PorcCompensatorioComisionFlat,
            t.FactorComisionFlat, t.ComisionCompensatorioCumplimientoCuotaGeneral,
            t.PorcCompensatorioCumplimientoCuotaGeneral,
            t.FactorCumplimientoCuotaGeneral,
            t.ComisionCompensatorioCantidadCuotasCumplidas,
            t.PorcCompensatorioCantidadCuotasCumplidas,
            t.FactorCantidadCuotasCumplidas, t.AfectaBeneficio, t.Porcentaje,
            t.ComisionPlusSobrePrecio, t.FactorPlusSobrePrecio,
            t.PorcentajePlusSobrePrecio, t.Concesion, t.FechaOrden,
            t.Sobreprecio, t.MontoRecibo, t.CondicionDePago
        FROM dbo.PCTemporal t
        INNER JOIN dbo.PCVendedor v ON v.IdVendedor = t.IdVendedor
        INNER JOIN dbo.PCTipoPago tp ON tp.Id = t.IdTipoPago
        WHERE t.IdPeriodo = @IdPeriodo;

        SELECT
            @RegistrosCopia = COUNT(*),
            @MontoCopia = ISNULL(SUM(CONVERT(NUMERIC(38,2), ISNULL(BsComision, 0))), 0)
        FROM dbo.PCTemporalCierreHistorico
        WHERE ExecutionId = @ExecutionId;

        IF @RegistrosCopia <> @RegistrosTemporal OR @MontoCopia <> @MontoTemporal
            RAISERROR(N'La copia temporal no coincide con el temporal de origen.', 16, 1);

        UPDATE dbo.PCProcesoCierreLog
        SET Etapa = N'PaseHistorico', RegistrosCopia = @RegistrosCopia, MontoCopia = @MontoCopia
        WHERE ExecutionId = @ExecutionId;

        INSERT INTO dbo.PCHistorico
        (
            Id, IdCliente, Transaccion, Documento, Linea, IdVendedor, Orden, Producto,
            MontoReal, BsComision, PorcFlat,
            ComisionRangoCumplimientoCuotaGeneral, PorcRangoCumplimientoCuotaGeneral,
            PorcCantidadCuotasCumplidas, ComisionCantidadCuotasCumplidas,
            CantidadCuotasCumplidas, TotalVentasMes, TotalCuotaMes,
            PeriodoDesde, PeriodoHasta, IdTipoPago, FechaRegistro,
            DescripcionTipoPago, MontoString, OrdenString, DocumentoString,
            MontoRealString, IdPeriodo, ConceptoNomina, Ficha, NombreVendedor,
            NombreOficina, IdOficina, NombreCliente, BsComisionString,
            ComisionCompensatorioComisionFlat, PorcCompensatorioComisionFlat,
            FactorComisionFlat, ComisionCompensatorioCumplimientoCuotaGeneral,
            PorcCompensatorioCumplimientoCuotaGeneral, FactorCumplimientoCuotaGeneral,
            ComisionCompensatorioCantidadCuotasCumplidas,
            PorcCompensatorioCantidadCuotasCumplidas, FactorCantidadCuotasCumplidas,
            AfectaBeneficio, Porcentaje, ComisionPlusSobrePrecio,
            FactorPlusSobrePrecio, PorcentajePlusSobrePrecio, Concesion,
            FechaOrden, Sobreprecio, MontoRecibo, CondicionDePago
        )
        SELECT
            CONVERT(NVARCHAR(50), NEWID()), b.IdCliente, b.Transaccion, b.Documento,
            b.Linea, b.IdVendedor, b.Orden, b.Producto, b.MontoReal,
            b.BsComision, b.PorcFlat, b.ComisionRangoCumplimientoCuotaGeneral,
            b.PorcRangoCumplimientoCuotaGeneral, b.PorcCantidadCuotasCumplidas,
            b.ComisionCantidadCuotasCumplidas, b.CantidadCuotasCumplidas,
            b.TotalVentasMes, b.TotalCuotaMes, b.PeriodoDesde, b.PeriodoHasta,
            b.IdTipoPago, b.FechaRegistro, b.DescripcionTipoPago, b.MontoString,
            b.OrdenString, b.DocumentoString, b.MontoRealString, b.IdPeriodo,
            b.ConceptoNominaResuelto, b.FichaResuelta, v.Nombre,
            o.NombreOficina, v.CodOficina,
            ISNULL(NULLIF(LTRIM(RTRIM(amo.NombreCliente)), N''), b.IdCliente),
            dbo.FN_FORMAT_NUMBER(b.BsComision, '2', ',', '.', '', ''),
            b.ComisionCompensatorioComisionFlat, b.PorcCompensatorioComisionFlat,
            b.FactorComisionFlat, b.ComisionCompensatorioCumplimientoCuotaGeneral,
            b.PorcCompensatorioCumplimientoCuotaGeneral,
            b.FactorCumplimientoCuotaGeneral,
            b.ComisionCompensatorioCantidadCuotasCumplidas,
            b.PorcCompensatorioCantidadCuotasCumplidas,
            b.FactorCantidadCuotasCumplidas, b.AfectaBeneficio, b.Porcentaje,
            b.ComisionPlusSobrePrecio, b.FactorPlusSobrePrecio,
            b.PorcentajePlusSobrePrecio, b.Concesion, b.FechaOrden,
            b.Sobreprecio, b.MontoRecibo, b.CondicionDePago
        FROM dbo.PCTemporalCierreHistorico b
        INNER JOIN dbo.PCVendedor v ON v.IdVendedor = b.IdVendedor
        LEFT JOIN dbo.PCOficina o ON o.CodOficina = v.CodOficina
        OUTER APPLY
        (
            SELECT TOP 1 a.NombreCliente
            FROM dbo.PCAñoMesOrden a
            WHERE a.Orden = b.Orden
            ORDER BY a.Id
        ) amo
        WHERE b.ExecutionId = @ExecutionId;

        SELECT
            @RegistrosHistorico = COUNT(*),
            @MontoHistorico = ISNULL(SUM(CONVERT(NUMERIC(38,2), ISNULL(BsComision, 0))), 0)
        FROM dbo.PCHistorico
        WHERE IdPeriodo = @IdPeriodo;

        IF @RegistrosHistorico <> @RegistrosCopia OR @MontoHistorico <> @MontoCopia
            RAISERROR(N'El historico no coincide con la copia temporal.', 16, 1);

        IF EXISTS
        (
            SELECT 1 FROM dbo.PCHistorico
            WHERE IdPeriodo = @IdPeriodo
              AND (NULLIF(LTRIM(RTRIM(Ficha)), N'') IS NULL
                   OR NULLIF(LTRIM(RTRIM(ConceptoNomina)), N'') IS NULL)
        )
            RAISERROR(N'El historico contiene ficha o concepto de nomina sin resolver.', 16, 1);

        /* Mantiene las columnas reconvertidas requeridas por consumidores legacy. */
        EXEC dbo.PCPaCXC013;

        EXEC dbo.PCSpResumenComisionHistorico @IdPeriodo;

        SELECT @MontoResumen = ISNULL(SUM(CONVERT(NUMERIC(38,2), ISNULL(Monto, 0))), 0)
        FROM dbo.PCResumenComisionHistorico
        WHERE IdPeriodo = @IdPeriodo;

        IF @MontoResumen <> @MontoHistorico
            RAISERROR(N'El resumen historico no coincide con el detalle.', 16, 1);

        UPDATE pm
        SET pm.FlagPagado = 1,
            pm.FechaPagado = GETDATE()
        FROM dbo.WSMY685 pm
        INNER JOIN dbo.PCTemporal t ON t.Documento = pm.IdPago
        WHERE t.IdPeriodo = @IdPeriodo
          AND t.Transaccion IN (N'PM', N'PN');

        /* Integraciones que el procedimiento legacy ejecutaba antes de limpiar. */
        EXEC POWERBI.dbo.PA_ActualizaTemporalComisiones;
        EXEC POWERBI.dbo.PA_ActualizaHistoricoComisiones;

        TRUNCATE TABLE dbo.PCTemporal;
        TRUNCATE TABLE dbo.PCComisionesTemporal;
        TRUNCATE TABLE dbo.PCResumenComisionTemporal;
        TRUNCATE TABLE dbo.PCResumenOficinaTemporal;

        UPDATE dbo.PCProceso
        SET RegistrosCerrados = @RegistrosHistorico,
            PeriodoCerrado = 1,
            Culminado = 1,
            Iniciado = 0,
            Accion = 0,
            UsuarioRegistro = ISNULL(@UsuarioCierre, UsuarioRegistro)
        WHERE Id = @IdProceso;

        UPDATE dbo.PCProcesoCierreLog
        SET Estado = N'Completado', Etapa = N'Fin', Mensaje = N'Success',
            RegistrosHistorico = @RegistrosHistorico,
            MontoHistorico = @MontoHistorico,
            FechaFin = GETDATE()
        WHERE ExecutionId = @ExecutionId;

        COMMIT TRANSACTION;
        SET @Message = N'Success';
    END TRY
    BEGIN CATCH
        SET @Error = ERROR_MESSAGE();

        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.PCProcesoCierreLog WHERE ExecutionId = @ExecutionId)
        BEGIN
            INSERT INTO dbo.PCProcesoCierreLog
            (
                IdProceso, IdPeriodo, ExecutionId, UsuarioCierre, Estado, Etapa,
                Mensaje, RegistrosTemporal, MontoTemporal, FechaFin
            )
            VALUES
            (
                @IdProceso, @IdPeriodo, @ExecutionId, @UsuarioCierre, N'Fallido',
                N'Rollback', @Error, @RegistrosTemporal, @MontoTemporal, GETDATE()
            );
        END;

        UPDATE dbo.PCProceso
        SET Iniciado = 0,
            Culminado = 0,
            Accion = 2
        WHERE Id = @IdProceso AND ISNULL(PeriodoCerrado, 0) = 0;

        SET @Message = @Error;
        RAISERROR(@Error, 16, 1);
    END CATCH;
END;
GO
