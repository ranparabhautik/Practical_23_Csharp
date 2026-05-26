using AutoMapper;
using EmployeeManagement.Models.DTOs;
using EmployeeManagement.Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.DAL.Mappings
{
    public class EmployeeMaping:Profile
    {
        public EmployeeMaping()
        {
            CreateMap<CreateEmployeeDTO, Employee>().ReverseMap();
            CreateMap<UpdateEmployeeDTO, Employee>().ReverseMap();
        }
    }
}
