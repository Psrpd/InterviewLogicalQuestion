using InterviewLogicalQuestion.Entities;

namespace InterviewLogicalQuestion.Services.Interfaces
{
    public interface IEmployeeService
    {
        Employee GetBySingle(string  name);
        Employee GetBySingleOrDefault(string name);
        Employee GetByFirst(string name);
        Employee GetByFirstOrDefault(string name);
    }
}
