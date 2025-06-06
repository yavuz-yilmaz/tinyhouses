using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TinyHouses.Models;

public class CommentAnswer
{
    [Key]
    public int CommentAnswerID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    public int CommentID { get; set; }

    [StringLength(500)]
    public string Answer { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey("UserID")]
    public User User { get; set; }

    [ForeignKey("CommentID")]
    public Comment ParentComment { get; set; } // Renamed from 'Comment' to avoid conflict
}