using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
    public delegate bool EmployeeCondition(Employee emp);
    public class EmployeeManager
    {
        private List<Employee> employees = new List<Employee>();

        public void Add(Employee emp)
        {
            if(employees.Any(e => e.Id == emp.Id))
            {
                Console.WriteLine("Employee ID already exists!");
                return;
            }

            employees.Add(emp);
            Console.WriteLine("Employee Added Successfully!");
        }

        public void Delete(int id)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);

            if(emp == null)
            {
                Console.WriteLine("Employee Not Found!");
                return;
            }

            employees.Remove(emp);
            Console.WriteLine("Employee Deleted Successfully!");
        }

        public void ShowAll()
        {
            if(employees.Count == 0)
            {
                Console.WriteLine("No Employees Found!");
                return;
            }

            foreach(var emp in employees)
            {
                emp.Print();
            }
        }

        public void Search(string name)
        {
            var emp = employees.FirstOrDefault
            (
                e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
            );

            if (emp == null)
            {
                Console.WriteLine("Employee Not Found!");
                return;
            }

            emp.Print();
        }

        public void Edit(int id)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);

            if (emp == null)
            {
                Console.WriteLine("Employee Not Found!");
                return;
            }

            Console.Write("New Name: ");
            string name = Console.ReadLine();
            if(!string.IsNullOrWhiteSpace(name))
                emp.Name = name;

            Console.Write("New Salary: ");
            string salary = Console.ReadLine();

            if(!string.IsNullOrWhiteSpace(salary))
            {
                if(double.TryParse(salary,out double newSalary))
                    emp.Salary = newSalary;
                else
                    Console.WriteLine("Invalid Salary!");

            }

            Console.Write("New Experience: ");
            string experience = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(experience))
            {
                if (int.TryParse(experience, out int newexperience))
                    emp.Experience = newexperience;
                else
                    Console.WriteLine("Invalid Experience!");

            }

            Console.WriteLine("Employee Updated Successfully!");
        }

        public void UpdateSalary(EmployeeCondition condition)
        {
            foreach(var  emp in employees)
            {
                if(condition(emp))
                {
                    emp.Salary += emp.Salary * 0.10;
                    Console.WriteLine($"{emp.Name} Salary Update");
                }
            }
        }

        public void SaveToFile(string path)
        {
            try
            {
                using(StreamWriter sw = new StreamWriter(path))
                {
                    sw.WriteLine("Id,Name,Salary,Experience");

                    foreach(var emp in employees)
                    {
                        sw.WriteLine($"{emp.Id},{emp.Name},{emp.Salary},{emp.Experience}");
                    }
                }

                Console.WriteLine("Data Saved Successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Saving File: {ex.Message}");
            }
        }

        public void LoadFromFile(string path)
        {
            try
            {
                if(!File.Exists(path))
                {
                    Console.WriteLine("File Not Found!");
                    return;
                }

                employees.Clear();

                var lines = File.ReadAllLines(path);

                if(lines.Length <= 1)
                {
                    Console.WriteLine("File Is Empty!");
                    return;
                }

                for (int i = 1;  i < lines.Length; i++)
                {
                    var line = lines[i].Trim();

                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var data = line.Split(',');

                    if(data.Length != 4)
                    {
                        Console.WriteLine($"Invalid Line: {line}");
                        continue;
                    }

                    bool ok1 = int.TryParse(data[0], out int id);
                    bool ok2 = double.TryParse(data[2], out double salary);
                    bool ok3 = int.TryParse(data[3], out int experience);

                    if (!ok1 || !ok2 || !ok3)
                    {
                        Console.WriteLine($"Invalid Data: {line}");
                        continue;
                    }

                    Employee emp = new Employee
                    (
                        id,
                        data[1],
                        salary,
                        experience
                    );
                    employees.Add(emp);
                }

                Console.WriteLine("Data Loaded Successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
            }
        }
    }
}
