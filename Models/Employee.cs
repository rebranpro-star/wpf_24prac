using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Models
{
    public class Employee : User
    {
        public Department Department { get; set; }
        public string Position { get; set; }

        public Employee(string login, string password, string name, string position, string deptName)
        {
            Login = login;
            Password = password;
            FullName = name;
            Position = position;
            Department = new Department { Name = deptName };
            Role = "Employee";
        }
    }
}

