using EmployeeManagement.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.BAL.Services.Interface
{
    public interface IEmployeeService
    {
        Task<object> GetEmployee(int? id);
        Task CreateEmployee(CreateEmployeeDTO dto);
        Task UpdateEmployee(UpdateEmployeeDTO dto);
        Task DeleteEmployee(int id);
    }
}
