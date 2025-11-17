using System.ComponentModel.DataAnnotations;

namespace EmployeeDataAnalyzerAPI.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Name required")]
        public string Name { get; set; }
        [Required(ErrorMessage ="Please enter a valid Deparment")]
        public string Department { get; set; }
        [Required(ErrorMessage ="Please enter skills in comma separated")]
        public List<string> Skills { get; set; }=new List<string>();
    }
}
