using SMS_MT5.Models;

namespace SMS_MT5.ViewModels
{
    public class ServiceReviewViewModel
    {
        public List<Service> SelectedServices { get; set; } = new();
        public List<int> SelectedServiceIds { get; set; } = new();
        public decimal Total => SelectedServices.Sum(s => s.Price);
    }
}
