
using System.Collections;

namespace WebExpress.Domane.Models.Entities
{
    public class Truck
    {
        public int Id { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string SerialNumber { get; set; }
        public double GrossWaight { get; set; }
        public bool IsAvailable { get; set; }

        public ICollection<Route> routes { get; set; }
    }
}
