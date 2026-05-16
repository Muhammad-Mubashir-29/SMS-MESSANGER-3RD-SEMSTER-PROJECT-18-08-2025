namespace SMS_MT5.Models
{
    public class UserService
    {
        public int Id { get; set; }
        public int UserId { get; set; } = 1; 
        public int ServiceId { get; set; }
        public DateTime ActivationDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Active";
    }
}
