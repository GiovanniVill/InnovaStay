using System;

namespace Model
{
    public class RoomModel
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
        public string Status { get; set; } = "Available";
        public int BedCount { get; set; } = 1;
        public string BedType { get; set; } = "Single Bed";
        public int Capacity { get; set; } = 1;
        public string Description { get; set; } = string.Empty;
        public string Inclusions { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}