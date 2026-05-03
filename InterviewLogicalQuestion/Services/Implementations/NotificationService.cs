using InterviewLogicalQuestion.Data;
using InterviewLogicalQuestion.Entities;
using InterviewLogicalQuestion.Services.Interfaces;

namespace InterviewLogicalQuestion.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly IUserService _userService;
        private readonly AppDbContext _context;

        public NotificationService(IUserService userService, AppDbContext context)
        {
            _userService = userService;
            _context = context;
        }

        public async Task<Notification> SendAsync(int userId, string message)
        {
            var user = await _userService.GetUserAsync(userId);

            var notification = new Notification
            {
                UserId = user.Id,
                Message = message,
                IsSent = true
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return notification;
        }
    }
}
