using System.Collections.Generic;
using System.Threading.Tasks;
using EmpManagementWebApp.Data;
using Microsoft.EntityFrameworkCore;

namespace EmpManagementWebApp.DAO
{
    public class EmployeesDao : IEmployeesDao
    {
        private readonly EmpManagementWebAppContext _context;

        public EmployeesDao(EmpManagementWebAppContext context)
        {
            _context = context;
        }

        public Task<List<Employee>> GetAllAsync()
        {
            return _context.Employees.ToListAsync();
        }

        public Task<Employee?> GetByIdAsync(int id)
        {
            return _context.Employees.FindAsync(id).AsTask();
        }

        public async Task AddAsync(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Employee employee)
        {
            _context.Update(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Employee employee)
        {
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }

        public Task<bool> ExistsAsync(int id)
        {
            return _context.Employees.AnyAsync(e => e.Id == id);
        }
    }
}
