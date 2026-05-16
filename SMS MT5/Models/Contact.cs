using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMS_MT5.Models
{
    public class Contact
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Number is required")]
        [RegularExpression(@"^\d{10,13}$", ErrorMessage = "Number must be 10–13 digits")]
        public string Number { get; set; }

 
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
