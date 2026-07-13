namespace GoldRateAPI.Models
{
    public class EditRequest
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string FieldName { get; set; } = string.Empty;
        public string OldValue { get; set; } = string.Empty;
        public string NewValue { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime RequestedAt { get; set; }
    }
}
