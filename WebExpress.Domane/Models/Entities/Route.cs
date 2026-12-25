
namespace WebExpress.Domane.Models.Entities
{
    public class Route
    {
        public int Id { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Distance { get; set; }

        public bool Completed { get; set; }

        public int DriverId { get; set; }
        public Driver Driver { get; set; }

        public int TruckId { get; set; }
        public Truck Truck { get; set; }
    }
}
