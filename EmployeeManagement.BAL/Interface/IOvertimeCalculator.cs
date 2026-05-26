using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.BAL.Interface
{
    public interface IOvertimeCalculator
    {
        decimal Calculate(decimal hours);
    }
}
