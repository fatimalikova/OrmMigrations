using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ORM.Models;

namespace ORM.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=SUN08\\MAIN;Database=ORMDb;Trusted_Connection=True; TrustServerCertificate =True;");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
