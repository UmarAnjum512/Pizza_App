using System.ComponentModel.DataAnnotations;

namespace Pizza_App.Models
{
    public class Users
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string First_Name { get; set; }

        [Required, StringLength(50)]
        public string Last_Name { get; set; }

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; }   

        [Required, DataType(DataType.Password), StringLength(100)]
        public string Password { get; set; }

        [Required, StringLength(20)]
        public string Role { get; set; }


    }
}
