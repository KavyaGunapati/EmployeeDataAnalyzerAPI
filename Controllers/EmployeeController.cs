using AutoMapper;
using EmployeeDataAnalyzerAPI.Data;
using EmployeeDataAnalyzerAPI.DTOs;
using EmployeeDataAnalyzerAPI.Models;
using EmployeeDataAnalyzerAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeDataAnalyzerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : Controller
    {
       private readonly IEmployeeService _employeeService;
        private readonly IMapper _mapper;
        public EmployeeController(IEmployeeService employeeService, IMapper mapper)
        {
            _employeeService = employeeService;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<List<EmployeeDTO>>> GetAllEmployees()
        {
            var employees = await _employeeService.GetAllEmployees();
            return Ok(_mapper.Map<List<EmployeeDTO>>(employees));
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDTO>> GetEmployeeById(int id)
        {
            var employee=await _employeeService.GetEmployeeById(id);
            if (employee == null) return NotFound();
            return Ok(_mapper.Map<EmployeeDTO>(employee));
        }
        [HttpPost]
        public async Task<ActionResult<EmployeeDTO>> AddEmployee([FromBody] CreateEmployeeDTo createDto)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);
            var employee=_mapper.Map<Employee>(createDto);
            var addedEmployee = await _employeeService.AddNewEmployee(employee);
            return CreatedAtAction(nameof(AddEmployee), new { id = addedEmployee.Id }, _mapper.Map<EmployeeDTO>(employee));

        }
        [HttpPut("{id}")]
        public async Task<ActionResult<EmployeeDTO>> UpdateEmployee(int id, [FromBody] CreateEmployeeDTo updateDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var updatedEmployee =  _mapper.Map<Employee>(updateDto);
            var result = await _employeeService.UpdateEmployee(id, updatedEmployee);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<EmployeeDTO>(result));

        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<EmployeeDTO>> DeleteEmployee(int id)
        {
            var deletedEmployee= await _employeeService.DeleteEmployee(id);
            if(deletedEmployee == null) return NotFound();
            return Ok(_mapper.Map<EmployeeDTO>(deletedEmployee));
        }
    }
}
