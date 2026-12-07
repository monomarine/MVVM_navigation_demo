using Microsoft.EntityFrameworkCore;
using MVVM_navigation_demo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_navigation_demo
{
    public class AppContext : DbContext
    {
        public DbSet<TaskItem> TaskItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;" +
                "Port=6666;" +
                "DataBase=AppDataBase;" +
                "Username=postgres;" +
                "Password=1"
                );
      
        }
    }
}
