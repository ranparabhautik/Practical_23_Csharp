using EmployeeManagement.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.DAL.Repositories.Interface
{
    public interface IEmployeeRepository
    {
        Task<Employee> GetEmployeeWithDepartment(int id);
    }
}
