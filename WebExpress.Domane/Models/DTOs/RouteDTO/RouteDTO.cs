
using WebExpress.Domane.Models.DTOs.DriverDTOs;
using WebExpress.Domane.Models.DTOs.TrukDTO;

namespace WebExpress.Domane.Models.DTOs.Route
{
    public class RouteDTO
    {
        public int Id { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Distance { get; set; }

        public bool Completed { get; set; }
        public DriverDTO GetDriverDTO { get; set; }
        public TruckDTO Truck { get; set; }

        //public int DriverId { get; set; }
       
    }
}
