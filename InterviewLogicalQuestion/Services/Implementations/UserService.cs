using InterviewLogicalQuestion.Data;
using InterviewLogicalQuestion.Entities;
using InterviewLogicalQuestion.Services.Interfaces;

namespace InterviewLogicalQuestion.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                throw new Exception("User not found");

            return user;
        }
    }
}
