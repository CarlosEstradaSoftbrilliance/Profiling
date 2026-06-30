namespace Profiling.Services
{
  
    using Dapper;
    using Microsoft.Data.SqlClient;
    using Profiling.Dtos;
    using Profiling.Infraestructura;
    using System.Data;
    using System.Text;

    public class HighLoadService : IHighLoadService
    {
        private readonly string _connectionString;

        public HighLoadService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AdventureWorks")
                ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<ReporteAltaCargaDTO> EjecutarProcesoPesadoAsync(int volumen, CancellationToken cancellationToken)
        {
            // Control de Hard Limit para proteger el servidor de un OutOfMemory
            if (volumen > 50000) volumen = 50000;

            using var conexion = new SqlConnection(_connectionString);

            var comando = new CommandDefinition(
                commandText: "Sales.usp_GetReporteCargaAlta",
                parameters: new { TopRegistros = volumen },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken
            );

            // 1. Carga I/O Bound: Descarga masiva de registros desde SQL Server
            var filas = (await conexion.QueryAsync<DetalleVentaRawDTO>(comando)).ToList();

            // 2. Carga CPU Bound: Procesamiento intensivo de datos y algoritmos de strings
            decimal montoAcumulado = 0;
            var builder = new StringBuilder();

            // Generamos un identificador único para el proceso
            string idProceso = Guid.NewGuid().ToString();

            foreach (var fila in filas)
            {
                // Verificación constante del token por si el cliente cancela la petición bajo estrés
                cancellationToken.ThrowIfCancellationRequested();

                montoAcumulado += fila.LineTotal;

                // Simulación de formateo complejo de texto (Carga de CPU)
                builder.Append($"[ID:{fila.SalesOrderDetailID}]-Prod:{fila.ProductName}-Cant:{fila.OrderQty}; ");
            }

            return new ReporteAltaCargaDTO(
                IdentificadorProceso: idProceso,
                TotalRegistrosProcesados: filas.Count,
                MontoTotalAcumulado: montoAcumulado,
                ResumenTextoComplejo: builder.ToString()
            );
        }
    }
}
