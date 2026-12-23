using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.Services
{
    public interface IEmployeeServices
    {
        List<Employee> GetAll();

        Employee? GetById(int id);

        Employee AddEmp(Employee employee);
        
        bool Update(int id, Employee employee);

        bool Delete(int id);
    }
}