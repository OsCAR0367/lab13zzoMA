namespace lab13zzoMA.DTOs;

// DTO para el Reporte 2: Ventas por Producto
public class ProductReportDto
{
    public string ProductName { get; set; }
    public int TotalQuantitySold { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalSalesAmount { get; set; }
}