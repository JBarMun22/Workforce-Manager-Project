/*******************************************************
Name: Jacob B Muntz Jr
Date: 11/22/2026
Purpose: Defines base employee class for the manager.
*******************************************************/
using System;

namespace Workforce_Manager_Project
{
    public abstract class Employee : IPayable
    {
        public int EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public Address EmployeeAddress { get; set; }
        public abstract decimal CalculateCompensation();

        public Employee(int empID, string fnam, string lnam, string email, string phon, Address empAdd)
        {
            EmployeeID = empID;
            FirstName = fnam;
            LastName = lnam;
            Email = email;
            PhoneNumber = phon;
            EmployeeAddress = empAdd;
        }
        public virtual void ShowEmployeeInfo()
        {
            Console.WriteLine($"Employee ID: {EmployeeID}");
            Console.WriteLine($"Name: {FirstName} {LastName}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Phone: {PhoneNumber}");
            Console.WriteLine($"Address: {EmployeeAddress.Street}, " +
                $"{EmployeeAddress.City}, " +
                $"{EmployeeAddress.State}, " +
                $"{EmployeeAddress.ZipCode}");
        }
    }
}