using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TinyHouses.Models
{
    [Table("TinyHouses")]
    public class TinyHouse
    {
        [Key]
        public int TinyHouseID { get; set; }

        [Required]
        [Column("Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column("Description")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Column("Location")]
        [StringLength(500)]
        public string Location { get; set; } = string.Empty;

        [Column("City")]
        public string City { get; set; } = string.Empty;

        [Column("Region")]
        public string Region { get; set; } = string.Empty;

        [Column("PricePerNight")]
        public decimal PricePerNight { get; set; }

        [Column("MaxGuests")]
        public int MaxGuests { get; set; }

        [Column("SizeSqm")]
        public decimal SizeSqm { get; set; }

        [Column("BedCount")]
        public int BedCount { get; set; }

        [Column("BathroomCount")]
        public int BathroomCount { get; set; }

        [Column("HasKitchen")]
        public bool HasKitchen { get; set; }

        [Column("HasWifi")]
        public bool HasWifi { get; set; }

        [Column("HasAirConditioner")]
        public bool HasAirConditioner { get; set; }

        [Column("HasGarden")]
        public bool HasGarden { get; set; }

        [Column("Rating")]
        [Range(0, 5)]
        public decimal Rating { get; set; } = 0;

        [Column("IsAvailable")]
        public bool IsAvailable { get; set; } = true;

        [Column("IsPopular")]
        public bool IsPopular { get; set; }

        [Required]
        [Column("ImageUrl")]
        public string ImageUrl { get; set; } = string.Empty;

        [Column("OwnerID")]
        public int OwnerID { get; set; }

        [ForeignKey("OwnerID")]
        public User? Owner { get; set; }

        // Navigation properties
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
