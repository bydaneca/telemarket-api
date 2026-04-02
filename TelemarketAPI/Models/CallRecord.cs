namespace TelemarketAPI.Models
{
    public class CallRecord
    {
        public int Id { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Outcome { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime CallDate { get; set; } = DateTime.UtcNow;
    }
}
