namespace lab13zzoMA.Services
{
    // Esta es la interfaz que tu controlador necesita
    public interface IReportService
    {
        // Genera el reporte y lo devuelve como un arreglo de bytes
        Task<byte[]> GenerateOrderReportAsync();
    }
}