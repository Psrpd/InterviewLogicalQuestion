using InterviewLogicalQuestion.DTOs;
using InterviewLogicalQuestion.DTOs.RequestDto;
using InterviewLogicalQuestion.Entities;
using InterviewLogicalQuestion.Repositories.Interfaces;
using InterviewLogicalQuestion.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterviewLogicalQuestion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersionNeutral]
    public class CheckoutController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CheckoutController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> Checkout(int userId)
        {
            // load user via repository
            var userRepo = _unitOfWork.GetRepository<User>();
            var user = await userRepo.Query().SingleOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                return NotFound($"User with id {userId} not found.");
            }

            // create order
            var order = new Order
            {
                UserId = userId,
                Amount = 1000m,
                OrderNumber = Guid.NewGuid().ToString("N").Substring(0, 10)
            };

            // create payment
            var payment = new Payment
            {
                UserId = userId,
                Amount = 1000m,
                PaymentMethod = "UPI",
                Status = "Success"
            };

            // create notification
            var notification = new Notification
            {
                UserId = userId,
                Message = "Order Successful"
            };

            // add to repositories
            var orderRepo = _unitOfWork.GetRepository<Order>();
            var paymentRepo = _unitOfWork.GetRepository<Payment>();
            var notificationRepo = _unitOfWork.GetRepository<Notification>();

            await orderRepo.AddAsync(order);
            await paymentRepo.AddAsync(payment);
            await notificationRepo.AddAsync(notification);

            await _unitOfWork.SaveAsync();

            return Ok(new CheckoutResponse
            {
                UserName = user.FirstName,
                OrderNumber = order.OrderNumber,
                PaymentStatus = payment.Status,
                NotificationMessage = notification.Message
            });
        }

        [HttpPost("create-user")]
        public IActionResult Create([FromBody] userReqDto userReqDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok("Employee created successfully");
        }

        [HttpPost("update-user")]
        public IActionResult Update([FromBody] userReqDto userReqDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok("Employee created successfully");
        }
    }
}
