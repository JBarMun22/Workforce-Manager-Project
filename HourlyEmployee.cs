/***************************************************
Name: Jacob B Muntz Jr
Date: 11/22/2026
Purpose: Defines the hourly wage employee class.
****************************************************/

using System;

namespace Workforce_Manager_Project
{
    public class HourlyEmployee : Employee
    {
        public decimal HourlyRate { get; set; }
        public decimal HoursWorked { get; set; }

        public HourlyEmployee(int empID, string fnam, string lnam, string email, string phon,
         Address empAdd, decimal rate, decimal work) : base(empID, fnam, lnam, email, phon, empAdd)
        {
            HourlyRate = rate;
            HoursWorked = work;
        }

        public override decimal CalculateCompensation()
        {
            return HourlyRate * HoursWorked;
        }

        public override void ShowEmployeeInfo()
        {
            base.ShowEmployeeInfo();
            Console.WriteLine($"Hourly Rate: {HourlyRate:C}");
            Console.WriteLine($"Hours Worked: {HoursWorked}");
            Console.WriteLine($"Calculated Compensation: {CalculateCompensation():C}");
        }
    }
}