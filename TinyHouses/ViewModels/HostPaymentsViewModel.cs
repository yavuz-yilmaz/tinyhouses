using TinyHouses.Models;

namespace TinyHouses.ViewModels;

public class HostPaymentsViewModel
{
    public IEnumerable<Payment> Payments { get; set; } = new List<Payment>();
    public IEnumerable<HostIncomeReport> IncomeReport { get; set; } = new List<HostIncomeReport>();
} 