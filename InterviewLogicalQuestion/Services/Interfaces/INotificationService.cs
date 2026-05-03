using InterviewLogicalQuestion.Entities;

namespace InterviewLogicalQuestion.Services.Interfaces
{
    public interface INotificationService
    {
        Task<Notification> SendAsync(int userId, string message);
    }
}
