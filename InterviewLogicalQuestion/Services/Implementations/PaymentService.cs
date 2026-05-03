using InterviewLogicalQuestion.Entities;
using InterviewLogicalQuestion.Repositories.Interfaces;
using InterviewLogicalQuestion.Services.Interfaces;
using System.Threading.Tasks;

namespace InterviewLogicalQuestion.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IUserService _userService;
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IUserService userService, IUnitOfWork unitOfWork)
        {
            _userService = userService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Payment> ProcessPaymentAsync(int userId, decimal amount)
        {
            var user = await _userService.GetUserAsync(userId);

            var payment = new Payment
            {
                UserId = user.Id,
                Amount = amount,
                PaymentMethod = "UPI",
                Status = "Success"
            };

            // use repository + unit of work
            var paymentRepo = _unitOfWork.GetRepository<Payment>();
            await paymentRepo.AddAsync(payment);
            await _unitOfWork.SaveAsync();

            return payment;
        }
    }
}
