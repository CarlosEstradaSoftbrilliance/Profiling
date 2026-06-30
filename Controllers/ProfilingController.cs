using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Profiling.Context;
using Profiling.Dtos;
using Profiling.Infraestructura;
using Profiling.Services;
using System.Data;

namespace Profiling.Controllers
{
    [ApiController]
    [Route("api/v1/orders")]
    public class ProfilingController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IHighLoadService _highLoadService;
        private readonly AdventureWorksContext _context;
        public ProfilingController(IOrderService orderService, IHighLoadService highLoadService, AdventureWorksContext context)
        {
            _orderService = orderService;
            _highLoadService = highLoadService;
            _context = context;
        }

        [HttpGet("paginado")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ResultadoPaginadoDTO<OrdenResumenDTO>))]
        public async Task<ActionResult<ResultadoPaginadoDTO<OrdenResumenDTO>>> GetOrdersAsync(
            [FromQuery] int page = 1,
            [FromQuery] int size = 20,
            CancellationToken cancellationToken = default) // Captura del token de cancelación del cliente HTTP
        {
            var resultado = await _orderService.ObtenerOrdenesPaginadasAsync(page, size, cancellationToken);

            return Ok(resultado);
        }

        [HttpGet("ef-core-paginado")]
        public async Task<IActionResult> GetOrdersEfCoreAsync(
            [FromQuery] int page = 1,
            [FromQuery] int size = 20,
            CancellationToken cancellationToken = default)
        {
            // Forzamos límites de control idénticos a los de Dapper
            if (page < 1) page = 1;
            if (size > 100) size = 100;

            // Parametrización estricta de ADO.NET para enviar al SP de forma segura
            var paramPagina = new SqlParameter("@PageNumber", SqlDbType.Int) { Value = page };
            var paramTamano = new SqlParameter("@PageSize", SqlDbType.Int) { Value = size };

            // Ejecución directa de comandos Raw SQL. Cero traducción de LINQ.
            var items = await _context.OrdenesResumen
                .FromSqlRaw("EXEC Sales.usp_GetSalesOrdersPaginado @PageNumber, @PageSize", paramPagina, paramTamano)
                .ToListAsync(cancellationToken);

            var resultado = new ResultadoPaginadoDTO<OrdenResumenDTO>(items, page, size);
            return Ok(resultado);
        }





        [HttpGet("stress")]
        public async Task<IActionResult> GetStressTestAsync(
        [FromQuery] int volumen = 5000,
        CancellationToken cancellationToken = default)
        {
            // Este endpoint está diseñado para ser atacado por herramientas de pruebas de carga
            var reporte = await _highLoadService.EjecutarProcesoPesadoAsync(volumen, cancellationToken);
            return Ok(reporte);
        }



    }
}
