using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagementSystem.Exceptions;

namespace EmployeeManagementSystem.Models
{
    public struct Contact
    {
        public string OfficeNumber { get; }
        public int Floor { get; }

        public Contact(string officeNumber, int floor)
        {
            if (string.IsNullOrWhiteSpace(officeNumber))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                throw new InvalidWorkInfoException("Ofis nomresi bos ola bilmez!");
                Console.ResetColor();
            }

            if (floor <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                throw new InvalidWorkInfoException("Mertebe 0 ve ya menfi ola bilmez!");
                Console.ResetColor();
            }
            OfficeNumber = officeNumber;
            Floor = floor;
        }

        public override string ToString()
        {
            return $"{OfficeNumber}, Floor {Floor}";
        }
    }

}
