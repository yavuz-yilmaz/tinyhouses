using System;
using System.ComponentModel.DataAnnotations;

namespace TinyHouses.Models
{
    public class Reservation
    {
        public int ReservationID { get; set; }
        public int UserID { get; set; }
        public int TinyHouseID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "Pending";

        // Navigation properties
        public User? User { get; set; }
        public TinyHouse? TinyHouse { get; set; }
        public Payment? Payment { get; set; }
    }
}
