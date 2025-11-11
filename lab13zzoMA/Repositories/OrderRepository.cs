using lab13zzoMA.DTO; // <-- CORRECCIÓN: 'DTO' singular, sin 's'
using lab13zzoMA;
using lab13zzoMA.DTOs; // El namespace de tu DbContext y Modelos
using Microsoft.EntityFrameworkCore;

namespace lab13zzoMA.Repositories
{
    // Ahora 'IOrderRepository' (que está en este mismo namespace) funcionará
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
            // (Tu código del Reporte 1)
            var reportData = await _context.Clients
                .Include(c => c.Orders)
                .ThenInclude(o => o.Orderdetails) 
                .ThenInclude(od => od.Product)
                .Select(client => new OrderReportDto
                {
                    ClientName = client.Name,
                    TotalOrders = client.Orders.Count(),
                    TotalAmount = client.Orders.SelectMany(o => o.Orderdetails)
                                        .Sum(od => od.Quantity * od.Product.Price)
                })
                .ToListAsync();

            return reportData;
        }

        // --- MÉTODO REPORTE 2 (Corregido) ---
        public async Task<List<ProductReportDto>> GetProductSalesSummaryAsync()
        {
            // Ahora 'ProductReportDto' (de lab13zzoMA.DTO) se encontrará
            var reportData = await _context.Products
                .Select(p => new ProductReportDto
                {
                    ProductName = p.Name,
                    UnitPrice = p.Price,
                    TotalQuantitySold = p.Orderdetails.Sum(od => od.Quantity),
                    TotalSalesAmount = p.Price * p.Orderdetails.Sum(od => od.Quantity)
                })
                .Where(dto => dto.TotalQuantitySold > 0) 
                .OrderByDescending(dto => dto.TotalSalesAmount)
                .ToListAsync();

            return reportData;
        }
    }
}