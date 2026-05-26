using EmployeeManagement.BAL.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.BAL.ConcreteClass
{
    public class OnSite_OversiteCalculator : IOvertimeCalculator
    {
        public decimal Calculate(decimal hours)
        {
            return hours*250;
        }
    }
}
