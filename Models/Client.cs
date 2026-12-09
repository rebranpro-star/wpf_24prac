using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Models
{
    public class Client : User
    {
        public string CardNumber { get; set; }

        public Client(string login, string password, string name, string cardNumber)
        {
            Login = login;
            Password = password;
            FullName = name;
            CardNumber = cardNumber;
            Role = "Client";
        }
    }
}

