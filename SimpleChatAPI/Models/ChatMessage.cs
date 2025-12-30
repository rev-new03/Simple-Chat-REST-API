namespace SimpleChatAPI.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public string? User { get; set; }
        public string? Message { get; set; }
        public DateTime TimeSent {  get; set; } = DateTime.UtcNow;
    }
}
