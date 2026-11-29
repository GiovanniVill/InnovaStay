using System;

namespace Model
{
    public class ReservationModel
    {
        public int ReservationId { get; set; }
        public int GuestId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Confirmed";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Guest ID info for check-in verification
        public string IdType { get; set; } = string.Empty;
        public string IdNumber { get; set; } = string.Empty;

        // Display properties for UI Grids
        public string GuestName { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
    }
}