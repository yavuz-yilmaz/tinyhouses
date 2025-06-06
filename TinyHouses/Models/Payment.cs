using System.ComponentModel.DataAnnotations;

namespace TinyHouses.Models;

public class Payment
{
    public int PaymentID { get; set; }
    public int ReservationID { get; set; }
    public int UserID { get; set; }
    public decimal Amount { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string? PaymentMethod { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; }
    public string? UserName { get; set; } // Sadece raporlama için
    
    // Navigation property
    public Reservation? Reservation { get; set; }
    public User? User { get; set; }
} 