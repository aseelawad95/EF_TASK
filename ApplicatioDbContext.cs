using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Task
{

    internal class ApplicatioDbContext : DbContext
    {
        public DbSet<User> users { get; set; }
        protected  override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=ASP13_Task;TrustServerCertificate=True;Trusted_Connection=True");
        }
    }
}
