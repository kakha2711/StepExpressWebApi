
namespace WebExpress.Domane.Models.DTOs.TrukDTO
{
    public class UpdateTruckDTO
    {
        public int Id { get; set; }
        public string Make { get; set; }
        public string Modeli { get; set; }
        public int Year { get; set; }
        public string SerialNumber { get; set; }
        public double GrossWaite { get; set; }
        public bool IsActive { get; set; }
    }
}
