/***************************************************
Name: Jacob B Muntz Jr
Date: 11/22/2026
Purpose: Defines the commissioned Employee class
****************************************************/

using System;

namespace Workforce_Manager_Project
{
    public class CommissionEmployee : Employee
    {
        public decimal CommissionRate { get; set; }
        public decimal SalesGenerated { get; set; }

        public CommissionEmployee(int empID, string fnam, string lnam, string email,
        string phon, Address empAdd, decimal comRate, decimal salGen) : base(empID, fnam, lnam, email, phon, empAdd)
        {
            CommissionRate = comRate;
            SalesGenerated = salGen;
        }

        public override decimal CalculateCompensation()
        {
            return SalesGenerated * CommissionRate;
        }

        public override void ShowEmployeeInfo()
        {
            base.ShowEmployeeInfo();
            Console.WriteLine($"Sales Generated: {SalesGenerated:C}");
            Console.WriteLine($"Commission Rate: {CommissionRate:P}");
            Console.WriteLine($"Calculated Commission: {CalculateCompensation():C}");
        }
    }
}