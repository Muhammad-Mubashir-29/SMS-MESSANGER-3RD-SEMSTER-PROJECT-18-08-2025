namespace SMS_MT5.ViewModels
{
    public class CheckoutViewModel
    {
        public List<int> SelectedServiceIds { get; set; } = new();
        public decimal Amount { get; set; }

     
        public string CardNumber { get; set; } = "";
        public string Expiry { get; set; } = "";
        public string CVV { get; set; } = "";
    }
}
