using EmployeeManagementSystem;
using System;

 
namespace EmployeeManagement

{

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

            Console.WriteLine($"{FirstName} {LastName} ({JobTitle}, {Department}) earns {CalculateSalary():C}");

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

            return MonthlySalary;

        }

    }

    public class PartTimeEmployee : Employee

    {

        public decimal RatePerHour { get; set; }

        public int TotalHoursWorked { get; private set; }

        public PartTimeEmployee(string firstName, string lastName, string department, string jobTitle, decimal ratePerHour)

            : base(firstName, lastName, department, jobTitle)

        {

            RatePerHour = ratePerHour;

            TotalHoursWorked = 0;

        }

        public void AddHours(int hours)

        {

            TotalHoursWorked += hours;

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

        public ContractEmployee(string firstName, string lastName, string department, string jobTitle, decimal ratePerHour)

            : base(firstName, lastName, department, jobTitle)

        {

            RatePerHour = ratePerHour;

            TotalHoursWorked = 0;

        }

        public void AddHours(int hours)

        {

            TotalHoursWorked += hours;

        }

        public override decimal CalculateSalary()

        {

            return RatePerHour * TotalHoursWorked;

        }

    }

}

