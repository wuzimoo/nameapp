// File: Program.cs
using System;
using System.Collections.Generic;
using System.Globalization;

namespace CompanyEmployees
{
    /// <summary>Interface for types that can generate simple textual reports.</summary>
    public interface IReportable
    {
        string GenerateReport();
    }

    /// <summary>Base employee with name, salary and virtual bonus calculation.</summary>
    public class Employee
    {
        public string Name { get; }
        public decimal Salary { get; }

        public Employee(string name, decimal salary)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));
            if (salary < 0)
                throw new ArgumentOutOfRangeException(nameof(salary), "Salary cannot be negative.");

            Name = name;
            Salary = salary;
        }

        public virtual decimal CalculateBonus() => 0m;

        public override string ToString() =>
            $"{GetType().Name}: {Name}, Salary={Salary.ToString("C", CultureInfo.InvariantCulture)}";
    }

    /// <summary>Manager: 20% bonus. Implements IReportable.</summary>
    public sealed class Manager : Employee, IReportable
    {
        public Manager(string name, decimal salary) : base(name, salary) { }

        public override decimal CalculateBonus() => Salary * 0.20m;

        public string GenerateReport()
        {
            var ci = CultureInfo.InvariantCulture;
            return $"[Manager Report] Name: {Name}; " +
                   $"Salary: {Salary.ToString("C", ci)}; " +
                   $"Bonus: {CalculateBonus().ToString("C", ci)}";
        }
    }

    /// <summary>Developer: 10% bonus.</summary>
    public sealed class Developer : Employee
    {
        public Developer(string name, decimal salary) : base(name, salary) { }

        public override decimal CalculateBonus() => Salary * 0.10m;
    }

    public static class Program
    {
        public static void Main()
        {
            var ci = CultureInfo.InvariantCulture;

            var employees = new List<Employee>
            {
                new Manager("Alice",   5000m),
                new Developer("Bob",   4000m),
                new Developer("Chloe", 4500m),
                new Manager("Daniil",  7000m)
            };

            foreach (var e in employees)
            {
                var role  = e.GetType().Name;
                var bonus = e.CalculateBonus();

                Console.WriteLine($"{role,-10} | {e.Name,-10} | " +
                                  $"Salary: {e.Salary.ToString("C", ci)} | " +
                                  $"Bonus: {bonus.ToString("C", ci)}");

                if (e is IReportable r)
                    Console.WriteLine("  " + r.GenerateReport());
            }
        }
    }
}