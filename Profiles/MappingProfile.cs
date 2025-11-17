using AutoMapper;
using EmployeeDataAnalyzerAPI.DTOs;
using EmployeeDataAnalyzerAPI.Models;

namespace EmployeeDataAnalyzerAPI.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee,EmployeeDTO>();
            CreateMap<CreateEmployeeDTo, Employee>();
        }

    }
}
