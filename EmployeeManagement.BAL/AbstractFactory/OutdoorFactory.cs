using EmployeeManagement.BAL.ConcreteClass;
using EmployeeManagement.BAL.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.BAL.AbstractFactory
{
    public class OutdoorFactory : IFactory
    {
        public IOvertimeCalculator GetCalc(string dept)
        {
            switch (dept)
            {
                case "sales":
                    return new Sales_OvertimeCalculator();

                case "onsite":
                    return new OnSite_OversiteCalculator();

                default:
                    throw new Exception("Invalid Operation");
            }
        }
    }
}
