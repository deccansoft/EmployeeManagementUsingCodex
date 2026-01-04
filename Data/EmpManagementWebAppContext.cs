using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmpManagementWebApp;
using EmpManagementWebApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmpManagementWebApp.Data
{
    public class EmpManagementWebAppContext : IdentityDbContext<ApplicationUser>
    {
        public EmpManagementWebAppContext (DbContextOptions<EmpManagementWebAppContext> options)
            : base(options)
        {
        }

        public DbSet<EmpManagementWebApp.Employee> Employees { get; set; } = default!;
    }
}
