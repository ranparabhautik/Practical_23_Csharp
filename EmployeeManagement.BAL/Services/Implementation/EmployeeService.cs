using AutoMapper;
using EmployeeManagement.BAL.Services.Interface;
using EmployeeManagement.DAL.Repositories.Interface;
using EmployeeManagement.Models.DTOs;
using EmployeeManagement.Models.Models;

namespace EmployeeManagement.BAL.Services.Implementation
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IGenericRepository<Employee> _repo;
        private readonly IMapper _mapper;
        public EmployeeService(IGenericRepository<Employee> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task CreateEmployee(CreateEmployeeDTO dto)
        {
            var employee = _mapper.Map<Employee>(dto);
            await _repo.Create(employee);
            
        }

        public async Task DeleteEmployee(int id)
        {
            await _repo.Delete(id);
        }

        public async Task<object> GetEmployee(int? id)
        {
            if (id.HasValue)
            {
                return await _repo.GetById(id.Value);
            }
            return await _repo.GetAll();
        }

        public async Task UpdateEmployee(UpdateEmployeeDTO dto)
        {
            var employee = await _repo.GetById(dto.Id);
            _mapper.Map(dto, employee);
            await _repo.Update(employee);
        }
    }
}
