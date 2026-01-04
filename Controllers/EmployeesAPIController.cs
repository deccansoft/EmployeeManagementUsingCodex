using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmpManagementWebApp;
using Microsoft.AspNetCore.Authorization;
using EmpManagementWebApp.BO;

namespace EmpManagementWebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class EmployeesAPIController : ControllerBase
    {
        private readonly IEmployeesBo _employeesBo;

        public EmployeesAPIController(IEmployeesBo employeesBo)
        {
            _employeesBo = employeesBo;
        }

        // GET: api/EmployeesAPI
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            return await _employeesBo.GetAllAsync();
        }

        // GET: api/EmployeesAPI/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var employee = await _employeesBo.GetByIdAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            return employee;
        }

        // PUT: api/EmployeesAPI/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmployee(int id, Employee employee)
        {
            if (id != employee.Id)
            {
                return BadRequest();
            }

            try
            {
                await _employeesBo.UpdateAsync(employee);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await EmployeeExistsAsync(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/EmployeesAPI
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Employee>> PostEmployee(Employee employee)
        {
            await _employeesBo.AddAsync(employee);

            return CreatedAtAction("GetEmployee", new { id = employee.Id }, employee);
        }

        // DELETE: api/EmployeesAPI/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _employeesBo.GetByIdAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            await _employeesBo.DeleteAsync(employee);

            return NoContent();
        }

        private Task<bool> EmployeeExistsAsync(int id)
        {
            return _employeesBo.ExistsAsync(id);
        }
    }
}
