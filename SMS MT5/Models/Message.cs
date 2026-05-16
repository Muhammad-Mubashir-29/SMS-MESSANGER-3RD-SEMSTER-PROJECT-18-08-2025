using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMS_MT5.Models
{
    public class Message
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Message content is required")]
        public string Content { get; set; }

        public DateTime SentAt { get; set; } = DateTime.Now;


        public int ContactId { get; set; }

        [ForeignKey("ContactId")]
        public Contact Contact { get; set; }
    }
}
