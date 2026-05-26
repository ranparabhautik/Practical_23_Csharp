using EmployeeManagement.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.BAL.Services.Interface
{
    public interface IAbstractOvertimeService
    {
        Task<OvertimeResponseDTO>Calculate(int emp_id,decimal hours);
    }
}
