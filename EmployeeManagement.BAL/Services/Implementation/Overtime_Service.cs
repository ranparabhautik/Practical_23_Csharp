using EmployeeManagement.BAL.FactoryPattern;
using EmployeeManagement.BAL.Interface;
using EmployeeManagement.BAL.Services.Interface;
using EmployeeManagement.DAL.Repositories.Interface;
using EmployeeManagement.Models.DTOs;
using EmployeeManagement.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.BAL.Services.Implementation
{
    public class Overtime_Service : IOvertime_service
    {
        private readonly IEmployeeRepository _repo;
        private readonly DepartmentFactory _factory;
        public Overtime_Service(IEmployeeRepository repo, DepartmentFactory factory)
        {
            _repo = repo;
            _factory = factory;
        }
        public async Task<object> CalculateOvertime(int emp_id, decimal hours)
        {
            var employee = await _repo.GetEmployeeWithDepartment(emp_id);
            if(employee != null)
            {
                string dept = employee.Department.Name.ToLower();
                IOvertimeCalculator calc = _factory.GetCalculator(dept);
                decimal payment = calc.Calculate(hours);

                return new OvertimeResponseDTO
                {
                    EmployeeId = employee.Id,
                    EmployeeName = employee.Name,
                    Department = dept,
                    Hours = hours,
                    OvertimePay = payment
                };
            }
            return null;
        }
    }
}
