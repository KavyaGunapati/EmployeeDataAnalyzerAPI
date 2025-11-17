using EmployeeDataAnalyzerAPI.Models;
using System.Text.Json;

namespace EmployeeDataAnalyzerAPI.Services
{
    public class JsonDataLoader
    {
        public static List<Employee> LoadEmployeedata(string filePath)
        {
            if (!File.Exists(filePath)) return new List<Employee>();

            var jsonData = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<Employee>>(jsonData, options) ?? new List<Employee>();
        }
    }
}