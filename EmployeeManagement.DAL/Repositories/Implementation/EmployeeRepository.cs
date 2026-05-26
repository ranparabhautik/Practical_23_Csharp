using EmployeeManagement.DAL.Data;
using EmployeeManagement.DAL.Repositories.Interface;
using EmployeeManagement.Models.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.DAL.Repositories.Implementation
{
    public class EmployeeRepository : GenericRepository<Employee>,IEmployeeRepository
    {
        public EmployeeRepository(AppDbContext context) : base(context)
        {

        }

        public async Task<Employee> GetEmployeeWithDepartment(int id)
        {
            var emp = await _context.Employees.Include(x => x.Department).FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            return emp;
        }
    }
}
