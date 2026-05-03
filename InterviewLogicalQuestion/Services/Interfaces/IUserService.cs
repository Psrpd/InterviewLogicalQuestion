using InterviewLogicalQuestion.Entities;

namespace InterviewLogicalQuestion.Services.Interfaces
{
    public interface IUserService
    {
        Task<User> GetUserAsync(int userId);
    }
}
