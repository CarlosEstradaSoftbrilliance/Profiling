namespace Profiling.Dtos
{
  
    // Representa la fila cruda que viene de la base de datos
    public record DetalleVentaRawDTO(
        int SalesOrderID,
        DateTime OrderDate,
        int SalesOrderDetailID,
        int ProductID,
        string ProductName,
        short OrderQty,
        decimal UnitPrice,
        decimal LineTotal
    );

    // Representa el reporte final procesado que se enviará al cliente
    public record ReporteAltaCargaDTO(
        string IdentificadorProceso,
        int TotalRegistrosProcesados,
        decimal MontoTotalAcumulado,
        string ResumenTextoComplejo
    );
}
