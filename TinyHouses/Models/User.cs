using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TinyHouses.Models;

public class User
{
    public int UserID { get; set; }

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public string? Fullname { get; set; }
    public bool IsActive { get; set; } = true;

    [Required]
    public string Role { get; set; } = "Tenant";

    // Navigation properties - Dapper tarafından görmezden gelinecek
    [JsonIgnore]
    public ICollection<TinyHouse> OwnedHouses { get; set; } = new List<TinyHouse>();
    
    [JsonIgnore]
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    
    [JsonIgnore]
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}