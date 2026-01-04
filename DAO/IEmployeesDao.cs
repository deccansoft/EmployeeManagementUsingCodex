using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmpManagementWebApp.DAO
{
    public interface IEmployeesDao
    {
        Task<List<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(Employee employee);
        Task<bool> ExistsAsync(int id);
    }
}
