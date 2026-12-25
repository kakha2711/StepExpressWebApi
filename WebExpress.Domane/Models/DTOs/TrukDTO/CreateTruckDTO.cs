
namespace WebExpress.Domane.Models.DTOs.TrukDTO
{
    public class CreateTruckDTO
    {
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string SerialNumber { get; set; }
        public double GrossWaight { get; set; }
        public bool IsAvailable { get; set; }
    }
}
