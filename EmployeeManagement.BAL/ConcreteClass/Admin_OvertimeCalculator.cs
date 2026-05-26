using EmployeeManagement.BAL.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.BAL.ConcreteClass
{
    public class Admin_OvertimeCalculator : IOvertimeCalculator
    {
        public decimal Calculate(decimal hours)
        {
            return hours * 120;
        }
    }
}
