using InterviewLogicalQuestion.Entities;
using InterviewLogicalQuestion.Repositories.Interfaces;
using InterviewLogicalQuestion.Services.Interfaces;
using System;
using System.Linq;

namespace InterviewLogicalQuestion.Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Employee GetBySingle(string name)
        {
            return _unitOfWork
                .GetRepository<Employee>()
                .Query()
                .Single(x => x.Name == name);
        }

        public Employee GetBySingleOrDefault(string name)
        {
            var emp = _unitOfWork
                .GetRepository<Employee>()
                .Query()
                .SingleOrDefault(x => x.Name == name);

            if (emp == null)
                throw new Exception("Employee not found");

            return emp;
        }

        public Employee GetByFirst(string name)
        {
            return _unitOfWork
                .GetRepository<Employee>()
                .Query()
                .First(x => x.Name == name);
        }

        public Employee GetByFirstOrDefault(string name)
        {
            var emp = _unitOfWork
                .GetRepository<Employee>()
                .Query()
                .FirstOrDefault(x => x.Name == name);

            if (emp == null)
                throw new Exception("Employee not found");

            return emp;
        }
    }
}
