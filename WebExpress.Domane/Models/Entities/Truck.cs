
using System.Collections;

namespace WebExpress.Domane.Models.Entities
{
    public class Truck
    {
        public int Id { get; set; }
        public string Make { get; set; }
        public string Modeli { get; set; }
        public int Year { get; set; }
        public string SerialNumber { get; set; }
        public double GrossWaite { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Route> routes { get; set; }
    }
}
