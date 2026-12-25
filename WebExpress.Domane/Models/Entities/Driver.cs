
namespace WebExpress.Domane.Models.Entities
{
    public class Driver
    {
        public int Id { get; set; }

        /// <summary>
        /// user FirstName This property represents the first name of the user. It is a string value that holds the user's given name. This is summary
        /// </summary>

        public string FirstName { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Route> Routes { get; set; }


        public string? ApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }
    }
}
