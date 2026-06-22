using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeManager manager = new EmployeeManager();

            while (true)
            {
                Console.WriteLine("\n===== Employee Management System =====");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Delete Employee");
                Console.WriteLine("3. Show All Employees");
                Console.WriteLine("4. Search Employee");
                Console.WriteLine("5. Edit Employee");
                Console.WriteLine("6. Update Salary");
                Console.WriteLine("7. Save Data");
                Console.WriteLine("8. Load Data");
                Console.WriteLine("9. Exit");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":

                        Console.Write("Id: ");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                        {
                            Console.WriteLine("Invalid Id!");
                            break;
                        }

                        Console.Write("Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Salary: ");
                        if (!double.TryParse(Console.ReadLine(), out double salary))
                        {
                            Console.WriteLine("Invalid Salary!");
                            break;
                        }

                        Console.Write("Experience: ");
                        if (!int.TryParse(Console.ReadLine(), out int exp))
                        {
                            Console.WriteLine("Invalid Experience!");
                            break;
                        }

                        manager.Add
                        (
                            new Employee(id, name, salary, exp)
                        );

                        break;

                    case "2":
                        Console.Write("Employee Id: ");

                        if (int.TryParse(Console.ReadLine(), out int deleteId))
                            manager.Delete(deleteId);
                        else
                            Console.WriteLine("Invalid Id!");
                        break;

                    case "3":
                        manager.ShowAll();
                        break;

                    case "4":
                        Console.Write("Employee Name: ");
                        manager.Search(Console.ReadLine());
                        break;

                    case "5":
                        Console.Write("Employee Id: ");

                        if (int.TryParse(Console.ReadLine(), out int editId))
                            manager.Edit(editId);
                        else
                            Console.WriteLine("Invalid Id!");

                        break;

                    case "6":
                        manager.UpdateSalary
                        (
                            emp => emp.Experience >= 5
                        );

                        break;

                    case "7":
                        manager.SaveToFile("employees.txt");
                        break;

                    case "8":
                        manager.LoadFromFile("employees.txt");
                        break;

                    case "9":
                        return;

                    default:
                        Console.WriteLine("Invalid Choice!");
                        break;
                }
            }
        }
    }
}
