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
    public class EmployeeServices : IEmployeeServices{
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

        private readonly object _lock = new();
        public List<Employee> GetAll()
        {
            lock (_lock)
            {
              return _employees.ToList();  
            }
            
        }
        public Employee? GetById(int id)
        {
            lock (_lock)
            {
                return _employees.FirstOrDefault(e => e.id ==id); 
            }
        }
        public Employee AddEmp(Employee employee)
        {
            lock (_lock)
            {
                employee.id = _employees.Count ==0  ? 1 : _employees.Max(e => e.id)+1;
                _employees.Add(employee);
                return employee;
            }
        }
        public bool Update(int id,Employee employee)
        {
            lock (_lock)
            {
                var EmpExist = _employees.FirstOrDefault(e => e.id == id);
                if(EmpExist == null)
                {
                    return false;
                }
                EmpExist.name = employee.name;
                EmpExist.salary = employee.salary;
                EmpExist.department = employee.department;
                return true;
            }
        }
        public bool Delete(int id)
        {
            lock (_lock)
            {
                var EmpDel = _employees.FirstOrDefault(e => e.id == id);
                if(EmpDel == null)
                {
                    return false;
                }
                _employees.Remove(EmpDel);
                return true;
            }
        }

        // public List<Employee> GetAll()
        // {
        //   return _employees;  
        // }

        // public Employee? GetById(int id)
        // {
        //     return _employees.FirstOrDefault(e => e.id == id);
        // }
        // public Employee AddEmp(Employee employee)
        // {
        //     employee.id = _employees.Count == 0 ? 1 : _employees.Max(e => e.id)+1;
        //     _employees.Add(employee);
        //     return employee;
        // }
    }
}