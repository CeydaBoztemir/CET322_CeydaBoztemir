using Microsoft.EntityFrameworkCore;
using System.Runtime.ConstrainedExecution;

namespace WebAppCoreMVCCodeFirst._24._03._2023_22.Models
{
    public class Context:DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionBuilder)
        {
            optionBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB2025;AttachDbFilename=C:\\Users\\ceyda\\source\\repos\\WebAppASPNETCoreCodeFirst_31.03.2023\\cet.mdf;Integrated Security=True");
        }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students{ get; set; } //Deneme

    }
}
