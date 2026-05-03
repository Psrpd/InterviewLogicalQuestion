using InterviewLogicalQuestion.Data;
using InterviewLogicalQuestion.Entities;
using InterviewLogicalQuestion.Services.Interfaces;

namespace InterviewLogicalQuestion.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IUserService _userService;
        private readonly AppDbContext _context;

        public OrderService(IUserService userService, AppDbContext context)
        {
            _userService = userService;
            _context = context;
        }

        public async Task<Order> CreateOrderAsync(int userId, decimal amount)
        {
            var user = await _userService.GetUserAsync(userId);

            var order = new Order
            {
                UserId = user.Id,
                Amount = amount,
                OrderNumber = Guid.NewGuid().ToString()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return order;
        }
    }
}
