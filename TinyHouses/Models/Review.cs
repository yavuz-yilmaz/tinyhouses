using System.ComponentModel.DataAnnotations;

namespace TinyHouses.Models;

public class Review
{
    public int ReviewID { get; set; }
    public int UserID { get; set; }
    public int TinyHouseID { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime ReviewDate { get; set; } = DateTime.Now;

    // Navigation properties
    public User? User { get; set; }
    public TinyHouse? TinyHouse { get; set; }
} 