using Profiling.Dtos;

namespace Profiling.Infraestructura
{
    public interface IOrderService
    {
        Task<ResultadoPaginadoDTO<OrdenResumenDTO>> ObtenerOrdenesPaginadasAsync
            (int pagina, int tamano, CancellationToken cancellationToken);
    }
}
