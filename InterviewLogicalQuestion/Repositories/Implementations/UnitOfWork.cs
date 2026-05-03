using InterviewLogicalQuestion.Data;
using InterviewLogicalQuestion.Repositories.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace InterviewLogicalQuestion.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        // Simple cache so multiple calls for same T return same repository instance during UoW lifetime
        private readonly ConcurrentDictionary<Type, object> _repositories = new();

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IRepository<T> GetRepository<T>()
            where T : class
        {
            var type = typeof(T);
            var repo = _repositories.GetOrAdd(type, _ => new Repository<T>(_context));
            return (IRepository<T>)repo!;
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
