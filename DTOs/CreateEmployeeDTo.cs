namespace EmployeeDataAnalyzerAPI.DTOs
{
    public class CreateEmployeeDTo
    {
        public string Name { get; set; }
        public string Department { get; set; }
        public List<string> Skills { get; set; }
    }
}
