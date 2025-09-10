namespace EventEase.Models
{
    public class Event
    {
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public string Location { get; set; } = string.Empty;

        // Attendance tracker
        public List<Participant> Participants { get; set; } = new();
    }

    public class Participant
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    // State management for user session
    public class UserSession
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public List<string> RegisteredEvents { get; set; } = new();
    }
}
