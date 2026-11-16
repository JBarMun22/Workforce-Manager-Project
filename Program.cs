/***************************************************
Name: Jacob B Muntz Jr
Date: 11/15/2026
Purpose: Main Program file for displaying information being used.
****************************************************/
using System;

namespace Workforce_Manager_Project
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Workforce Manager");
            Console.WriteLine("Week 1 - Employee Management");
            Console.WriteLine("Jacob B Muntz Jr");
            Console.WriteLine("==========================================");

            Console.WriteLine("\nWelcome to the Workforce Manager!");
            Console.WriteLine("\nThis application demonstrates managing employee information.");

            Address empAdd = new Address(
                "123 Main Street",
                "Henderson",
                "NC",
                "27536"
            );

            SalariedEmployee employee1 = new SalariedEmployee(
                1001,
                "John",
                "Smith",
                "john.smith@email.com",
                "252-555-0142",
                empAdd,
                65000m
            );

            Console.WriteLine("\n---- Employee Information ----");
            employee1.ShowEmployeeInfo();
        }
    }
}
