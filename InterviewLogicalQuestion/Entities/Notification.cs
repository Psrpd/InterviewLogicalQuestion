namespace InterviewLogicalQuestion.Entities
{
    public class Notification
    {
        public int Id { get; set; }

        public string Message { get; set; }
        public bool IsSent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; }
        public User User { get; set; }
    }
}
