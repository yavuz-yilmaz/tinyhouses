namespace TinyHouses.Models;

public class HostIncomeReport
{
    public int TinyHouseID { get; set; }
    public string HouseName { get; set; } = string.Empty;
    public int TotalReservations { get; set; }
    public int CompletedReservations { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal AverageIncomePerReservation { get; set; }
} 