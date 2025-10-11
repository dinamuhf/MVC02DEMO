using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RouteG04.DAL.Data.Configrations;
using RouteG04.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace RouteG04.DAL.Data.Contexts
{
    public class ApplicationDBContext(DbContextOptions<ApplicationDBContext> options): DbContext(options)

    {
        public DbSet<Department> Departments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ModelBuilder modelBuilder1 = modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
