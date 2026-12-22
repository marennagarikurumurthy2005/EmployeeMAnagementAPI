// using System;
// using System.Collections.Generic;
// using System.Linq;

// namespace EmployeeManagementAPI.Services
// {
//     public class EmployeeServices
//     {
//         public  int GetBonus(int salary)
//         {
//             decimal bonus = salary*0.20m;
//             return Convert.ToInt32(bonus);
//         }
//     }
// }

using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.Services
{
    public class EmployeeServices{
        private readonly List<Employee> _employees = new List<Employee>()
        {
            new Employee
            {
                id = 1,
                name = "Murthy",
                salary = 50000,
                department = "IT"
            },
            new Employee
            {
                id = 2,
                name = "Rahul",
                salary = 30000,
                department = "HR"
            }
        };

        public List<Employee> GetAll()
        {
            return _employees;
        }

        public Employee? GetById(int id)
        {
            return _employees.FirstOrDefault(e => e.id == id);
        }
        public Employee AddEmp(Employee employee)
        {
            employee.id = _employees.Count == 0 ? 1 : _employees.Max(e => e.id)+1;
            _employees.Add(employee);
            return employee;
        }
    }
}