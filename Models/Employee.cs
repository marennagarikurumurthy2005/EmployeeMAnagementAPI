using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
namespace EmployeeManagementAPI.Models
{
    public class Employee
    {
        public int id{get;set;}
        public string name{get;set;} = string.Empty;
        public decimal salary{get;set;}
        public string department{get;set;} = string.Empty;
    }
}