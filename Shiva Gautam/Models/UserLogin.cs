using System.ComponentModel.DataAnnotations;

namespace Shiva_Gautam.Models
{
    public class UserLogin 
    {

        [Key]
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
