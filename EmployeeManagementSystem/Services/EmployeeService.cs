using EmployeeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using EmployeeManagementSystem.Exceptions;
using Newtonsoft.Json;
using FileLoadException = EmployeeManagementSystem.Exceptions.FileLoadException;


namespace EmployeeManagementSystem.Services
{
    class EmployeeService
    {
        public static List<Employee> employees = new List<Employee>();
        public static string path = "C:\\Users\\user\\Desktop\\APA201\\EmployeeManagementSystem\\EmployeeManagementSystem\\Data\\employee.json";
        public static void SaveToFile(List<Employee> employees)
        {
            var json = JsonConvert.SerializeObject(employees, Formatting.Indented);
            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine(json);
            }
        }

        
        public static void LoadFromFile()
        {
            try
            {
                if (!File.Exists(path))
                {
                    employees = new List<Employee>();
                    return;
                }

                string json;
                using (StreamReader sr = new StreamReader(path))
                {
                    json = sr.ReadToEnd();
                }

                employees = JsonConvert.DeserializeObject<List<Employee>>(json) ?? new List<Employee>();
            }
            catch
            {
                Console.ForegroundColor = ConsoleColor.Red;
                throw new FileLoadException("Fayl oxunmadı !");
                Console.ResetColor();
            }
        }
        public static void AddEmployee(Employee employee)
        {
            if (employees.Any(s => s.Id == employee.Id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                throw new DuplicateEmployeeException("Bu employee artiq sistemde var");
                Console.ResetColor();
            }
            else
            {
                employees.Add(employee);
                SaveToFile(employees);
                
            }
        }

        public static void RemoveEmployee(int id)
        {
            if (employees.Any(s => s.Id == id))
            {
                Employee findedEmployee = employees.Find(s => s.Id == id);
                employees.Remove(findedEmployee);
                SaveToFile(employees);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Employee ugurla silindi");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Sistemde bel bir employee yoxdur");
                Console.ResetColor();
            }


        }
        public static Employee SearchEmployee(int id)
        {
            if (employees.Any(s => s.Id == id))
            {
                Employee findedmployee = employees.Find(s => s.Id == id);
                return findedmployee;

            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Bele bir employee yoxdur");
                Console.ResetColor();
            }
            return null;

        }
        public static void UpdateEmployee(Employee updated)
        {
            var oldemp = SearchEmployee(updated.Id);
            if (oldemp == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Employee tapilmadi!");
                Console.ResetColor();
                return;
            }

            employees.Remove(oldemp);
            employees.Add(updated);
            SaveToFile(employees);

        }
        public static void PrintAllEmployees()
        {
            if (employees.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Sistemde hec bir employee yoxdur.");
                Console.ResetColor();
                return;
            }
            foreach (Employee employee in employees)
            {
                employee.PrintInfo();
                Console.WriteLine("----------------------------");
            }
        }
        public static List<Employee> SortEmployee(string secim)
        {
            switch (secim.Trim().ToLower())
            {
                case "id":
                    return employees.OrderBy(s => s.Id).ToList();
                case "name":
                    return  employees.OrderBy(s => s.Name).ToList();
                case "salary":
                    return employees.OrderBy(s => s.Salary).ToList();
                case "department":
                    return  employees.OrderBy(s => s.Department).ToList();
                case "position":
                    return employees.OrderBy(s => s.Position).ToList();
                case "floor":
                    return employees.OrderBy(s => s.WorkInfo.Floor).ToList();
                case "officenumber":
                    return employees.OrderBy(s => s.WorkInfo.OfficeNumber).ToList();

                default:
                    return  employees;
            }
        }
        public static List<Employee> FilterEmployee(string type, string value)
        {
            type = type.Trim().ToLower();
            value = value.Trim().ToLower();

            switch (type)
            {
                case "id":
                    int id = int.Parse(value);
                    return employees.Where(e => e.Id == id).ToList();

                case "name":
                    return employees.Where(e => e.Name.ToLower().Contains(value)).ToList();

                case "department":
                    return employees.Where(e => e.Department.ToLower().Contains(value)).ToList();

                case "position":
                    return employees.Where(e => e.Position.HasValue && e.Position.Value.ToString().ToLower() == value).ToList();



                case "salarymin":
                    decimal min = decimal.Parse(value);
                    return employees.Where(e => e.Salary >= min).ToList();

                case "salarymax":
                    decimal max = decimal.Parse(value);
                    return employees.Where(e => e.Salary <= max).ToList();

                case "floor":
                    int floor = int.Parse(value);
                    return employees.Where(e => e.WorkInfo.Floor == floor).ToList();

                case "officenumber":
                    return employees.Where(e => e.WorkInfo.OfficeNumber.ToLower().Contains(value)).ToList();

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Bele filter yoxdur!");
                    Console.ResetColor();
                    return new List<Employee>();
            }
        }


    }
}
