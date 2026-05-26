using EmployeeManagement.BAL.AbstractFactory;
using EmployeeManagement.BAL.Interface;
using EmployeeManagement.BAL.Services.Interface;
using EmployeeManagement.DAL.Repositories.Interface;
using EmployeeManagement.Models.DTOs;

namespace EmployeeManagement.BAL.Services.Implementation
{
    public class ABSOvertimeService: IAbstractOvertimeService
    {
        private readonly IEmployeeRepository _repo;
        private readonly ABSDeptFactory _absfactory;

        public ABSOvertimeService(IEmployeeRepository repo, ABSDeptFactory absfactory)
        {
            _repo = repo;
            _absfactory = absfactory;
        }

        public async Task<OvertimeResponseDTO> Calculate(int emp_id, decimal hours)
        {
            var employee = await _repo.GetEmployeeWithDepartment(emp_id);
            if (employee == null)
            {
                return null;
            }
            string dept = employee.Department.Name.ToLower();
            IFactory factory = _absfactory.GetFactory(dept);
            IOvertimeCalculator calc = factory.GetCalc(dept);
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

       
    }
}
