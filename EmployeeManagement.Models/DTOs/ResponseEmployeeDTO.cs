using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Models.DTOs
{
    internal class ResponseEmployeeDTO
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public decimal Salary { get; set; }

        public string DepartmentName { get; set; }

        public string EmailId { get; set; }

        public DateTime JoiningDate { get; set; }

        public bool Status { get; set; }
    }
}
