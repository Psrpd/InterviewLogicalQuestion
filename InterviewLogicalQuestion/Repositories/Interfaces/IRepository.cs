using System.Linq;
using System.Threading.Tasks;

namespace InterviewLogicalQuestion.Repositories.Interfaces
{
    public interface IRepository<T>
        where T : class
    {
        IQueryable<T> Query();
        Task AddAsync(T entity);
        void Add(T entity);
        void Remove(T entity);
    }
}
