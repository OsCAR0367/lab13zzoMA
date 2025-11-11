using lab13zzoMA;
using lab13zzoMA.Services; // El namespace de tu Servicio
using Microsoft.AspNetCore.Mvc;

namespace lab13zzoMA.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // La ruta será /api/Reports
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        // Inyectamos el Servicio que creamos
        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        // --- ESTE ES EL ENDPOINT DEL REPORTE 1 ---
        [HttpGet("orders-summary")] // La ruta será /api/Reports/orders-summary
        public async Task<IActionResult> GetClientOrderSummaryReport()
        {
            // 1. Llamamos al servicio para generar el archivo Excel
            var excelBytes = await _reportService.GenerateOrderReportAsync();

            // 2. Definimos el nombre del archivo que se descargará
            string fileName = $"Reporte_Pedidos_Clientes_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            // 3. Devolvemos el archivo
            // Le decimos al navegador que es un archivo Excel para que lo descargue
            return File(
                excelBytes, 
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                fileName);
        }

        // Aquí podrías agregar el endpoint para el Reporte 2
    }
}