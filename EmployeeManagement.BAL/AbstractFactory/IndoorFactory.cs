using EmployeeManagement.BAL.ConcreteClass;
using EmployeeManagement.BAL.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.BAL.AbstractFactory
{
    public class IndoorFactory : IFactory
    {
        public IOvertimeCalculator GetCalc(string dept)
        {
            switch (dept)
            {
                case "it":
                    return new IT_OvertimeCalculator();

                case "hr":
                    return new HR_OvertimeCalculator();

                case "admin":
                    return new Admin_OvertimeCalculator();

                default:
                    throw new Exception("Invalid Operation");
            }
        }
    }
}
