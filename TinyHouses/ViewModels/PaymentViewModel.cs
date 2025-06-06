using TinyHouses.Models;

namespace TinyHouses.ViewModels
{
    public class PaymentViewModel
    {
        public TinyHouse House { get; set; }
        public Reservation Reservation { get; set; }
        
        public Payment Payment { get; set; }
        public int TotalDays { get; set; }
        public decimal TotalPrice { get; set; }
    }
}