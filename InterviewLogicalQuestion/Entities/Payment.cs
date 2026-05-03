namespace InterviewLogicalQuestion.Entities
{
    public class Payment
    {
        public int Id { get; set; }

        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        // FK
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
