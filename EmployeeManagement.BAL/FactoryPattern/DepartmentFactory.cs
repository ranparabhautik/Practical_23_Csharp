using EmployeeManagement.BAL.ConcreteClass;
using EmployeeManagement.BAL.Interface;

namespace EmployeeManagement.BAL.FactoryPattern
{
    public class DepartmentFactory
    {
        public IOvertimeCalculator GetCalculator(string dname)
        {
            switch (dname)
            {
                case "it":
                    return new IT_OvertimeCalculator();

                case "hr":
                    return new HR_OvertimeCalculator();

                case "sales":
                    return new Sales_OvertimeCalculator();

                case "admin":
                    return new Admin_OvertimeCalculator();

                case "onsite":
                    return new OnSite_OversiteCalculator();

                default:
                    throw new Exception("Invalid Operation");
            }
        }
    }
}
