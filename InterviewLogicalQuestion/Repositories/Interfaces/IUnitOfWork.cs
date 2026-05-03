using System;
using System.Threading.Tasks;

namespace InterviewLogicalQuestion.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<T> GetRepository<T>() where T : class;
        Task<int> SaveAsync();
    }
}
