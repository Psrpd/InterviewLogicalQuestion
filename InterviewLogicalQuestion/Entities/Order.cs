namespace InterviewLogicalQuestion.Entities
{
    public class Order
    {
        public int Id { get; set; }

        public string OrderNumber { get; set; }
        public decimal Amount { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        // FK
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
