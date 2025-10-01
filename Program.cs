using System;

namespace EmployeeManagementSystem
{
    public interface IEmployee
    {
        decimal CalculateSalary();
        void DisplaySalary();
    }

    public abstract class Employee : IEmployee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Department { get; set; }
        public string JobTitle { get; set; }

        protected Employee(string firstName, string lastName, string department, string jobTitle)
        {
            FirstName = firstName;
            LastName = lastName;
            Department = department;
            JobTitle = jobTitle;
        }

        public abstract decimal CalculateSalary();

        public virtual void DisplaySalary()
        {
            Console.WriteLine($"Name: {FirstName} {LastName}");
            Console.WriteLine($"Department: {Department}");
            Console.WriteLine($"Job Title: {JobTitle}");
            Console.WriteLine($"Calculated Salary: {CalculateSalary()}");
            Console.WriteLine("-----------------------------------");
        }
    }

    public class FullTimeEmployee : Employee
    {
        public decimal MonthlySalary { get; set; }

        public FullTimeEmployee(string firstName, string lastName, string department, string jobTitle, decimal monthlySalary)
            : base(firstName, lastName, department, jobTitle)
        {
            MonthlySalary = monthlySalary;
        }

        public override decimal CalculateSalary()
        {
            return MonthlySalary * 12; 
        }
    }

    public class PartTimeEmployee : Employee
    {
        public decimal RatePerHour { get; set; }
        public int TotalHoursWorked { get; private set; }

        public PartTimeEmployee(string firstName, string lastName, string department, string jobTitle, decimal ratePerHour, int hoursWorked)
            : base(firstName, lastName, department, jobTitle)
        {
            RatePerHour = ratePerHour;
            TotalHoursWorked = hoursWorked;
        }

        public override decimal CalculateSalary()
        {
            return RatePerHour * TotalHoursWorked;
        }
    }

    public class Intern : Employee
    {
        public decimal MonthlyStipend { get; set; }

        public Intern(string firstName, string lastName, string department, string jobTitle, decimal monthlyStipend)
            : base(firstName, lastName, department, jobTitle)
        {
            MonthlyStipend = monthlyStipend;
        }

        public override decimal CalculateSalary()
        {
            return MonthlyStipend;
        }
    }

    public class ContractEmployee : Employee
    {
        public decimal RatePerHour { get; set; }
        public int TotalHoursWorked { get; private set; }

        public ContractEmployee(string firstName, string lastName, string department, string jobTitle, decimal ratePerHour, int hoursWorked)
            : base(firstName, lastName, department, jobTitle)
        {
            RatePerHour = ratePerHour;
            TotalHoursWorked = hoursWorked;
        }

        public override decimal CalculateSalary()
        {
            return RatePerHour * TotalHoursWorked;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== EMPLOYEE MANAGEMENT SYSTEM ===\n");
            Console.WriteLine("--- Employee Salary Information ---");

            IEmployee fullTime = new FullTimeEmployee("Princeess", "Satsatin", "IT", "Software Engineer", 30000);
            fullTime.DisplaySalary();

            IEmployee partTime = new PartTimeEmployee("Mico", "Balicorta", "HR", "Assistant", 150,200);
            partTime.DisplaySalary();

            IEmployee intern = new Intern("Danaia", "Dingson", "Marketing", "Intern", 30000);
            intern.DisplaySalary();

            IEmployee contract = new ContractEmployee("King", "Marasigan", "Finance", "Consultant", 150,200);
            contract.DisplaySalary();

            Console.WriteLine("\nSalary Calculation:");
            Console.WriteLine("FullTimeEmployee: Monthly salary × 12");
            Console.WriteLine("PartTimeEmployee: Hours worked × Hourly rate");
            Console.WriteLine("Intern: Monthly Stipend");
            Console.WriteLine("ContractEmployee: Hours worked × Hourly rate");
        }
    }
}

