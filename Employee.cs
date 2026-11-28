/*******************************************************
Name: Jacob B Muntz Jr
Date: 11/27/2026
Purpose: Defines base employee class for the manager.
*******************************************************/
using System;

namespace Workforce_Manager_Project
{
    // Abstract base class provides shared employee properties and behavior.
    public abstract class Employee : IPayable
    {
        // Private setter prevents external classes from changing the employee ID.
        public int EmployeeID { get; private set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public Address EmployeeAddress { get; private set; }
        
        // Requires derived classes to implement their own compensation calculations.
        public abstract decimal CalculateCompensation();

        protected Employee(int empID, string fnam, string lnam, string email, string phon, Address empAdd)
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