using EmployeeManagementSystem.Exceptions;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Models
{

    abstract class Person
    {
        public int Id { get; set; }
        

        private string _name;
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    throw new NameEmptyException("Ad bos ola bilmez!");
                    Console.ResetColor();

                }
                if (value.Length < 3 || value.Length > 25)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    throw new NameLengthException("Ad uzunlugu 3 den kicik ve 25 den boyuk ola bilmez ! ");
                    Console.ResetColor();
                }
                _name = value;
            }

        }
        

        public abstract void PrintInfo();
        

    }
}
