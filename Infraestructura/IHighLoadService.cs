using Profiling.Dtos;

namespace Profiling.Infraestructura
{
    public interface IHighLoadService
    {
        Task<ReporteAltaCargaDTO> EjecutarProcesoPesadoAsync(int volumen, CancellationToken cancellationToken);
    }
}
