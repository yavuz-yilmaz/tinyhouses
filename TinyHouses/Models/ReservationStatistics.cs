namespace TinyHouses.Models;

public class ReservationStatistics
{
    public int TotalReservations { get; set; }
    public int PendingReservations { get; set; }
    public int ApprovedReservations { get; set; }
    public int CancelledReservations { get; set; }
    public int RejectedReservations { get; set; }
    public decimal AverageStayDuration { get; set; }
    public decimal TotalRevenue { get; set; }
} 