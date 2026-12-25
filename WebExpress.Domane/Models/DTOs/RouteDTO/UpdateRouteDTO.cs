

namespace WebExpress.Domane.Models.DTOs.Route
{
    public class UpdateRouteDTO
    {
        //public int Id { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Distance { get; set; }
        public bool Completed { get; set; }
        public int DriverId { get; set; }
        public int TruckId { get; set; }

    }
}
