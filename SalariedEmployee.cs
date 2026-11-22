/******************************************
Name: Jacob B Muntz Jr
Date: 11/22/2026
Purpose: Defines the salaried employee class.
This class demonstrates inheritance, as it directly inherits information from the Employee class.
******************************************/
using System;
namespace Workforce_Manager_Project
{
    public class SalariedEmployee : Employee
    {
        public decimal AnnualSalary { get; set; }

        public SalariedEmployee(int empID, string fnam, string lnam, string email, string phon, Address empAdd, decimal annsal)
            : base(empID, fnam, lnam, email, phon, empAdd)
        {
            AnnualSalary = annsal;
        }

        public override void ShowEmployeeInfo()
        {
            base.ShowEmployeeInfo();
            Console.WriteLine($"Annual Salary: {AnnualSalary:C}");
        }

        public override decimal CalculateCompensation()
        {
            return AnnualSalary;
        }
    }
}