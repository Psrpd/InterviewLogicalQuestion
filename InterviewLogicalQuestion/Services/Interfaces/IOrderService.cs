using InterviewLogicalQuestion.Entities;

namespace InterviewLogicalQuestion.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(int userId, decimal amount);
    }
}
