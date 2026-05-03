using InterviewLogicalQuestion.Entities;

namespace InterviewLogicalQuestion.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<Payment> ProcessPaymentAsync(int userId, decimal amount);
    }
}
