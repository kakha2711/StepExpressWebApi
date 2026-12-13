
namespace WebExpress.Domane.Models.Entities
{
    public class Driver
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Route> routes { get; set; }


        //public int UserId { get; set; }
        //public ApplicationUser User { get; set; }
    }
}
