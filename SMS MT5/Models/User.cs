using System.ComponentModel.DataAnnotations;

namespace SMS_MT5.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Username is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d{10,13}$", ErrorMessage = "Phone number must be between 10 and 13 digits")]
        public string PhoneNumber { get; set; }

  
        public ICollection<Contact> Contacts { get; set; } = new List<Contact>();
    }
}
