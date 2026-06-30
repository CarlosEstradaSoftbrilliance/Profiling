namespace Profiling.Dtos
{
    public record OrdenResumenDTO(
    int SalesOrderID,
    DateTime OrderDate,
    string SalesOrderNumber,
    int CustomerID,
    decimal TotalDue);

    // Estructura genérica y limpia para respuestas paginadas
    public record ResultadoPaginadoDTO<T>(
        List<T> Items,
        int PageNumber,
        int PageSize
    );
}
