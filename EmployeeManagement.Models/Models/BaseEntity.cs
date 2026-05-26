using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Models.Models
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
