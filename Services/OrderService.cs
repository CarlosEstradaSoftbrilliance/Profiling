using Dapper;
using Microsoft.Data.SqlClient;
using Profiling.Dtos;
using Profiling.Infraestructura;
using Profiling.Metricas;
using System.Data;
using System.Diagnostics;

namespace Profiling.Services
{
    public class OrderService: IOrderService
    {
        private readonly string _connectionString;
        private readonly ILogger<OrderService> _logger;
        private readonly ProfilingMetrics _metrics;
        // Inyectamos la cadena de conexión directamente desde las configuraciones (appsettings.json)
        public OrderService(IConfiguration configuration, ILogger<OrderService> logger, ProfilingMetrics metrics)
        {
            _connectionString = configuration.GetConnectionString("AdventureWorks")
                ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger;
            _metrics = metrics; 
        }

        public async Task<ResultadoPaginadoDTO<OrdenResumenDTO>> ObtenerOrdenesPaginadasAsync(
            int pagina, int tamano, CancellationToken cancellationToken)
        {
            const string nombreSP = "Sales.usp_GetSalesOrdersPaginado";
            // 1. Hard Limits de protección para la RAM del host
            if (pagina < 1) pagina = 1;
            if (tamano > 100) tamano = 100;

            _metrics.ConsultasTotales.Add(1, new KeyValuePair<string, object?>("StoredProcedure", nombreSP));


            // 2. Definición de parámetros para el SP
            var parametros = new DynamicParameters();
            parametros.Add("@PageNumber", pagina, DbType.Int32);
            parametros.Add("@PageSize", tamano, DbType.Int32);


            // 3. Conexión clásica optimizada
            using var conexion = new SqlConnection(_connectionString);

            // Creamos la definición del comando vinculando el CancellationToken para el control de cancelaciones
            var comandoDefinicion = new CommandDefinition(
                commandText: nombreSP,
                parameters: parametros,
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken
            );

            var cronometro = Stopwatch.StartNew();

            try
            {
                var resultadoQuery = await conexion.QueryAsync<OrdenResumenDTO>(comandoDefinicion);
                var items = resultadoQuery.ToList();

                cronometro.Stop();

                // 🟢 MÉTRICA 2: Registrar la latencia exacta en el Histograma
                _metrics.TiempoEjecucionSP.Record(
                    cronometro.ElapsedMilliseconds,
                    new KeyValuePair<string, object?>("StoredProcedure", nombreSP),
                    new KeyValuePair<string, object?>("PageSizeRequested", tamano));

                _logger.LogInformation("Procedimiento almacenado executado con éxito. BaseDeDatos: {Database}, TiempoDeEjecucionMs: {ElapsedMilliseconds}",
                    "AdventureWorks", cronometro.ElapsedMilliseconds);

                return new ResultadoPaginadoDTO<OrdenResumenDTO>(items, pagina, tamano);
            }
            catch (SqlException ex)
            {
                cronometro.Stop();

                // 🟢 MÉTRICA 3: Si la Base de Datos falla (Timeout, caída), disparamos el contador de errores
                _metrics.ErroresBaseDatos.Add(1,
                    new KeyValuePair<string, object?>("StoredProcedure", nombreSP),
                    new KeyValuePair<string, object?>("ErrorNumber", ex.Number)); // Código de error nativo de SQL Server

                _logger.LogError(ex, "Error crítico al ejecutar el SP {StoredProcedure} en SQL Server.", nombreSP);
                throw;
            }
        }
    }
}
