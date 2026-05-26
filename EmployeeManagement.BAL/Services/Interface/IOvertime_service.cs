using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.BAL.Services.Interface
{
    public interface IOvertime_service
    {
        Task<object> CalculateOvertime(int emp_id, decimal hours);
    }
}
