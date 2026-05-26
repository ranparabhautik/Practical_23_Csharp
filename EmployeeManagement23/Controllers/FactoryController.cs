using EmployeeManagement.BAL.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FactoryController : ControllerBase
    {
        private readonly IOvertime_service _factoryservice;
        private readonly IAbstractOvertimeService _abstractfactoryservice;
        public FactoryController(IOvertime_service factoryservice, IAbstractOvertimeService abstractfactoryservice)
        {
            _abstractfactoryservice = abstractfactoryservice;
            _factoryservice = factoryservice;
        }


        // for factory pattern
        [HttpGet("factorypattern")]
        public async Task<ActionResult> FactoryPattern(int id,decimal hours)
        {
            var res = await _factoryservice.CalculateOvertime(id, hours);
            if(res == null)
            {
                return NotFound("Employee not found");
            }
            return Ok(new
            {
                x  =" Factory Pattern",
                Data = res
            });
        }



        [HttpGet("abstractfactory")]
        public async Task<ActionResult> AbstractFactory(int id,decimal hours)
        {
            var res = await _abstractfactoryservice.Calculate(id,hours);
            if(res == null)
            {
                return NotFound("Employee not found");
            }
            return Ok(new
            {
                x="Abstract Factory",
                Data  = res
            });
        }



    }


}
