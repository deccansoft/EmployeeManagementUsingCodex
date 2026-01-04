using System.Collections.Generic;
using System.Threading.Tasks;
using EmpManagementWebApp.DAO;

namespace EmpManagementWebApp.BO
{
    public class EmployeesBo : IEmployeesBo
    {
        private readonly IEmployeesDao _employeesDao;

        public EmployeesBo(IEmployeesDao employeesDao)
        {
            _employeesDao = employeesDao;
        }

        public Task<List<Employee>> GetAllAsync()
        {
            return _employeesDao.GetAllAsync();
        }

        public Task<Employee?> GetByIdAsync(int id)
        {
            return _employeesDao.GetByIdAsync(id);
        }

        public Task AddAsync(Employee employee)
        {
            return _employeesDao.AddAsync(employee);
        }

        public Task UpdateAsync(Employee employee)
        {
            return _employeesDao.UpdateAsync(employee);
        }

        public Task DeleteAsync(Employee employee)
        {
            return _employeesDao.DeleteAsync(employee);
        }

        public Task<bool> ExistsAsync(int id)
        {
            return _employeesDao.ExistsAsync(id);
        }
    }
}
