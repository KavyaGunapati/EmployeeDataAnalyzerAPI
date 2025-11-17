using EmployeeDataAnalyzerAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace EmployeeDataAnalyzerAPI.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) 
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            var converter = new ValueConverter<List<string>, string>(
                v => string.Join(",", v),//convert List to string
                 v => v.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList()//convert string back to list
                                                                      );
            modelBuilder.Entity<Employee>()
                .Property(e => e.Skills)
                .HasConversion(converter);
        }
    }
}
