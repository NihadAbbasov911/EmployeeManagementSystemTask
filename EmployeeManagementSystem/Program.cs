using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;


namespace EmployeeManagementSystem
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            EmployeeService.LoadFromFile();

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("------Employee Management System'e Xos Gelmisiniz------ ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Zehmet Olmasa Etmek Istediyiniz Emeliyati Secin ");
                Console.WriteLine("Add Employee ucun    '1' duymesini secin ");
                Console.WriteLine("Remove Employee ucun '2' duymesnin secin ");
                Console.WriteLine("Search Employee ucun '3' duymesnin secin ");
                Console.WriteLine("Update Employe ucun  '4' duymesini secin ");
                Console.WriteLine("List Employee ucun   '5' duymesnin secin ");
                Console.WriteLine("Sort Employee ucun   '6' duymesnin secin ");
                Console.WriteLine("Filter Employee ucun '7' duymesnin secin ");
                Console.WriteLine("Proqramdan cixmaq  ucun '0' duymenisi secin");
                Console.ResetColor();
                string secim = Console.ReadLine();

                try
                {
                    switch (secim)
                    {
                        case "1":
                            AddEmployeeFlow();
                            break;
                        case "2":
                            RemoveEmployeeFlow();
                            break;
                        case "3":
                            SearchEmployeeFlow();
                            break;
                        case "4":
                            UpdateEmployeeFlow();
                            break;
                        case "5":
                            ListEmployeesFlow();
                            break;
                        case "6":
                            SortEmployeesFlow();
                            break;
                        case "7":
                            FilterEmployeesFlow();
                            break;
                        case "0":
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("Proqramdan cixilir...");
                            Console.ResetColor();
                            return;

                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Sehv secim");
                            Console.ResetColor();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.ResetColor();
                }

                Console.WriteLine();
            }
        }
        static void AddEmployeeFlow()
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(" Melumatlari  Daxil edin ");
                Console.ResetColor();

                Console.WriteLine("Id :");
                int id =int.Parse(Console.ReadLine());
                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Position  :  (Junior || Middle || Senior || Manager): ");
                string? Position = Console.ReadLine();
                Position? position=string.IsNullOrEmpty(Position) ? null : Enum.Parse<Position>(Position);
                

                Console.Write("Salary: ");
                string? Salary =Console.ReadLine();
                decimal? salary=string.IsNullOrEmpty(Salary) ? null : Convert.ToDecimal(Salary);
                Console.Write("Department: ");
                string dept = Console.ReadLine();

                Console.Write("Office Number: ");
                string office = Console.ReadLine();
                Console.Write("Floor: ");
                int floor = int.Parse(Console.ReadLine());

                Contact workInfo = new Contact(office, floor);
                Employee employee = new Employee(id,name, position, salary, dept, workInfo);

                EmployeeService.AddEmployee(employee);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Employee Ugurla elave olundu!");
                Console.ResetColor();   


            }

           
        
        static void RemoveEmployeeFlow()
        {

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Silmek istediyiniz employee melumatini 'ID'ni daxil edin ");
            Console.ResetColor();
            int id = int.Parse(Console.ReadLine());
            EmployeeService.RemoveEmployee(id);
        }
        static void SearchEmployeeFlow()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Axtarmaq istediyiniz employee melumatini 'ID'ni daxil edin :");
            Console.ResetColor();
            int id =int.Parse(Console.ReadLine());
            Employee employee = EmployeeService.SearchEmployee(id);
            employee.PrintInfo();
        }
        static void UpdateEmployeeFlow()
        {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Deyismek istediyiniz Employee Id sini yazin: ");
                Console.ResetColor();
                int id = int.Parse(Console.ReadLine());

                var existingEmployee = EmployeeService.SearchEmployee(id);
                if (existingEmployee == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Employee tapilmadi!");
                    Console.ResetColor();
                    return;
                }

                Console.Write("Name (Bu melumat deyisilmiyecekse bos qoyun ): ");
                string name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name)) name = existingEmployee.Name;

                Console.Write("Position (Bu melumat deyisilmiyecekse bos qoyun ): ");
                string newposition = Console.ReadLine();
                Position? position = string.IsNullOrWhiteSpace(newposition) ? existingEmployee.Position : Enum.Parse<Position>(newposition);

                Console.Write("Salary (Bu melumat deyisilmiyecekse bos qoyun ): ");
                string newsalary = Console.ReadLine();
                decimal? salary = string.IsNullOrWhiteSpace(newsalary) ? existingEmployee.Salary : Convert.ToDecimal(newsalary);

                Console.Write("Department (Bu melumat deyisilmiyecekse bos qoyun ): ");
                string department = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(department)) department = existingEmployee.Department;

                Console.Write("Office Number (Bu melumat deyisilmiyecekse bos qoyun ): ");
                string newoffice = Console.ReadLine();
                string officeNumber = string.IsNullOrWhiteSpace(newoffice) ? existingEmployee.WorkInfo.OfficeNumber : newoffice;

                Console.Write("Floor (Bu melumat deyisilmiyecekse bos qoyun ): ");
                string newfloor = Console.ReadLine();
                int floor = string.IsNullOrWhiteSpace(newfloor) ? existingEmployee.WorkInfo.Floor : int.Parse(newfloor);

                Contact updatedContact = new Contact(officeNumber, floor);

                Employee updated = new Employee(id, name, position, salary, department, updatedContact);

                EmployeeService.UpdateEmployee(updated);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Employee ugurla yenilendi!");
                Console.ResetColor();  
            }
        static void ListEmployeesFlow()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("---------------");
            Console.ResetColor();
            EmployeeService.PrintAllEmployees();
        }
        static void SortEmployeesFlow()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Sort novunu secin:");
            Console.ResetColor();
            Console.WriteLine(" ID üzre");
            Console.WriteLine(" Name üzre");
            Console.WriteLine(" Salary üzre");
            Console.WriteLine(" Department üzre");
            Console.WriteLine(" Position üzre");
            Console.WriteLine(" Floor üzre");
            Console.WriteLine(" OfficeNumber üzre");
            string secim=Console.ReadLine();
            List <Employee> employees = EmployeeService.SortEmployee(secim);
            employees.ForEach(employee => employee.PrintInfo());

        }
        static void FilterEmployeesFlow()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Filter novunu secin:");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" id");
            Console.WriteLine(" name");
            Console.WriteLine(" salarymin");
            Console.WriteLine(" salarymax");
            Console.WriteLine(" department");
            Console.WriteLine(" position");
            Console.WriteLine(" floor");
            Console.WriteLine(" officenumber");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Filter novu: ");
            string type = Console.ReadLine();

            Console.Write("Deyer: ");
            string value = Console.ReadLine();
            Console.ResetColor();
            var result = EmployeeService.FilterEmployee(type, value);

            if (result.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Hec bir employee tapılmadı.");
                Console.ResetColor();
                return;
            }
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Filter neticeleri:");
            Console.ResetColor();
            result.ForEach(e => e.PrintInfo());
        }


    }

}
          
        

