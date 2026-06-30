using System.Diagnostics.Metrics;
namespace Profiling.Metricas
{
    public class ProfilingMetrics
    {

        // El nombre del medidor debe ser único para tu aplicación
        public const string MeterName = "AdventureWorks.API.Metrics";
        private readonly Meter _meter;

        // Declaración de los instrumentos básicos
        public Counter<long> ConsultasTotales { get; }
        public Histogram<double> TiempoEjecucionSP { get; }
        public Counter<long> ErroresBaseDatos { get; }

        public ProfilingMetrics()
        {
            _meter = new Meter(MeterName, "1.0.0");

            // 1. Contador: Solo incrementa (tráfico)
            ConsultasTotales = _meter.CreateCounter<long>(
                name: "adventureworks_orders_requested_total",
                description: "Cantidad total de solicitudes de órdenes procesadas.");

            // 2. Histograma: Mide duraciones y distribuye en percentiles (latencia)
            TiempoEjecucionSP = _meter.CreateHistogram<double>(
                name: "adventureworks_sp_duration_milliseconds",
                unit: "ms",
                description: "Tiempo que tarda el procedimiento almacenado en SQL Server.");

            // 3. Contador de errores: Monitorea la tasa de fallas del motor
            ErroresBaseDatos = _meter.CreateCounter<long>(
                name: "adventureworks_db_errors_total",
                description: "Cantidad de excepciones críticas capturadas al conectar a la BD.");
        }
    
    }
}
