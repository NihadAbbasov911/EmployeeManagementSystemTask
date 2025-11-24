using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagementSystem.Exceptions;
using EmployeeManagementSystem.Interfaces;


namespace EmployeeManagementSystem.Models
{
    class Employee : Person,IPrintable
    {
        public Position? Position { get; set; }

        private decimal? _salary;
        public decimal? Salary
        {
            get
            {
                return _salary;
            }
            set
            {
                if (value != null && value <= 0)

                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    throw new InvalidSalaryException("Maas menfi olabilmez");
                    Console.ResetColor();
                }
                _salary = value;
            }
        }
        private string _department;
        public string Department
        {
            get
            {
                return _department;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    throw new NameEmptyException("Department adi bos qoyula bilmez!");
                    Console.ResetColor();
                }
                if (value.Length < 5 || value.Length > 6)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    throw new NameLengthException("Departmen adi 5 den kicik ve 6 dan boyuk ola bilmez");
                    Console.ResetColor();
                }
                _department = value;
            }
        }
        public DateTime HireDate { get; }
        public Contact WorkInfo { get; }
        public Employee(int id,string name, Position? position, decimal? salary, string department, Contact workInfo)
            
        {
            this.Id = id;
            this.Name = name;
            this.Position = position;
            this.Salary = salary;
            this.Department = department;
            this.WorkInfo = workInfo;
            
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"{Id}|{Name}|{(Position.HasValue ? Position.Value : "N/A")}|{(Salary.HasValue ? Salary.Value : "N/A")}|{Department}|{HireDate.ToShortDateString()}|{WorkInfo}");
            
                
        }






    }
}
