using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Models.DTOs
{
    public class OvertimeResponseDTO
    {
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public string Department { get; set; }

        public decimal Hours { get; set; }

        public decimal OvertimePay { get; set; }
    }
}
