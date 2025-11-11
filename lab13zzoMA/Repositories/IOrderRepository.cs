using lab13zzoMA.DTO;
using lab13zzoMA.DTOs;
using Microsoft.EntityFrameworkCore;

namespace lab13zzoMA.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly Lab13Context _context;

        public OrderRepository(Lab13Context context)
        {
            _context = context;
        }

        // --- MÉTODO REPORTE 1 (Ya existe) ---
        public async Task<List<OrderReportDto>> GetClientOrderSummaryAsync()
        {
            // ... (tu código existente)
        }

        // --- AÑADIR ESTE NUEVO MÉTODO (REPORTE 2) ---
        public async Task<List<ProductReportDto>> GetProductSalesSummaryAsync()
        {
            // Usamos GroupBy para agrupar por Producto
            var reportData = await _context.Products
                .Select(p => new ProductReportDto
                {
                    ProductName = p.Name,
                    UnitPrice = p.Price,
                    
                    // Sumamos la cantidad de todos los Orderdetails asociados a este producto
                    TotalQuantitySold = p.Orderdetails.Sum(od => od.Quantity),
                    
                    // Calculamos el total de ventas (Precio * Cantidad Total)
                    TotalSalesAmount = p.Price * p.Orderdetails.Sum(od => od.Quantity)
                })
                .Where(dto => dto.TotalQuantitySold > 0) // Solo mostrar productos que se han vendido
                .OrderByDescending(dto => dto.TotalSalesAmount) // Ordenar por los más vendidos
                .ToListAsync();

            return reportData;
        }
    }
}