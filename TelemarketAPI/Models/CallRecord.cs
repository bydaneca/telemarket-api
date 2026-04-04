namespace TelemarketAPI.Models
{
    public class CallRecord
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public Restaurant? Restaurant { get; set; }
        public string ContactName { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string Outcome { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string Actions { get; set; } = string.Empty;
        public DateTime? ActionDate { get; set; }
        public DateTime CallDate { get; set; } = DateTime.UtcNow;
    }
}
