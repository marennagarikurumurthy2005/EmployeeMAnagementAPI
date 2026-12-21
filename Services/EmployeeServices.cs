using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagementAPI.Services
{
    public class EmployeeServices
    {
        public  int GetBonus(int salary)
        {
            decimal bonus = salary*0.20m;
            return Convert.ToInt32(bonus);
        }
    }
}