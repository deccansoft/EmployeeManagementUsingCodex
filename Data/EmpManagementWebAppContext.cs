using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EmpManagementWebApp;

namespace EmpManagementWebApp.Data
{
    public class EmpManagementWebAppContext : DbContext
    {
        public EmpManagementWebAppContext (DbContextOptions<EmpManagementWebAppContext> options)
            : base(options)
        {
        }

        public DbSet<EmpManagementWebApp.Employee> Employees { get; set; } = default!;
    }
}
