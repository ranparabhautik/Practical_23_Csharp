using EmployeeManagement.BAL.FactoryPattern;
using EmployeeManagement.BAL.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.BAL.AbstractFactory
{
    public interface IFactory
    {
        IOvertimeCalculator GetCalc(string dept);
    }
}
