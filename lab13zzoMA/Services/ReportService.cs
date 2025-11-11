using ClosedXML.Excel; // ¡Importante! Aquí usamos ClosedXML
using lab13zzoMA.Repositories; // Para IOrderRepository
using System.IO;

namespace lab13zzoMA.Services
{
    public class ReportService : IReportService
    {
        private readonly IOrderRepository _repository;

        // Inyectamos el Repositorio que ya creamos
        public ReportService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<byte[]> GenerateOrderReportAsync()
        {
            // 1. Obtener los datos usando el repositorio
            var data = await _repository.GetClientOrderSummaryAsync();

            // 2. Crear el libro de Excel con ClosedXML
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("ResumenPedidos");

                // 3. Aplicar Estilos (como en la Parte 5)
                var headerRow = worksheet.Row(1);
                headerRow.Style.Font.Bold = true;
                headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

                // 4. Escribir Encabezados
                worksheet.Cell(1, 1).Value = "Nombre Cliente";
                worksheet.Cell(1, 2).Value = "Total Pedidos";
                worksheet.Cell(1, 3).Value = "Monto Total";

                // 5. Escribir Datos (Insertar la lista de DTOs)
                // (Nota: 'InsertData' es eficiente para listas)
                worksheet.Cell(2, 1).InsertData(data);

                // Ajustar columnas al contenido
                worksheet.Columns().AdjustToContents();

                // 6. Guardar en un stream de memoria y devolver como byte[]
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}