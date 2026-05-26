using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.BAL.AbstractFactory
{
    public class ABSDeptFactory
    {
        public IFactory GetFactory(string dept)
        {
            switch (dept)
            {
                case "it":
                case "hr":
                case "admin":
                    return new IndoorFactory();

                case "sales":
                case "onsite":
                    return new OutdoorFactory();

                default:
                    throw new Exception("Invalid Operation");
            }
        }
    }
}
