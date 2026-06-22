using System;

namespace EmployeeManagementSystem.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public double Salary { get; set; }
        public int Experience { get; set; }

        public Employee(int id, string name, double salary, int experience)
        {
            Id = id;
            Name = name;
            Salary = salary;
            Experience = experience;
        }

        public void Print()
        {
            Console.WriteLine($"{Id} | {Name} | {Salary} | {Experience}");
        }
    }
}
