using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TinyHouses.Models;

public class Comment
{
    [Key]
    public int CommentID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    public int TinyHouseID { get; set; }

    [Required]
    [Range(1, 5)]
    public byte Star { get; set; }

    [StringLength(500)]
    public string CommentText { get; set; } // Renamed from 'Comment' to avoid conflict

    [Required]
    public DateTime CreatedAt { get; set; }
    
    public DateTime UpdatedAt { get; set; }
    // Navigation properties
    [ForeignKey("UserID")]
    public User User { get; set; }

    [ForeignKey("TinyHouseID")]
    public TinyHouse TinyHouse { get; set; }
}