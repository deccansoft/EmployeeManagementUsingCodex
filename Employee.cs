using System.ComponentModel.DataAnnotations;
using EmpManagementWebApp.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;

namespace EmpManagementWebApp
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Salary { get; set; }
    }

}