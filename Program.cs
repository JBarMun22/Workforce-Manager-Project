/***************************************************
Name: Jacob B Muntz Jr
Date: 12/04/2026
Purpose: Main Program file for displaying information being used.
****************************************************/
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace Workforce_Manager_Project
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("Workforce Manager");
            Console.WriteLine("Week 4 - Employee Management");
            Console.WriteLine("Jacob B Muntz Jr");
            Console.WriteLine("==========================================");

            Console.WriteLine("\nWelcome to the Workforce Manager!");
            Console.WriteLine("\nThis application demonstrates managing employee information.");
            Console.WriteLine("This application will also display sample employee information and compensation calculations.");
            DatabaseManager db = new DatabaseManager();
            SQLiteConnection conn = db.Connect();
            db.CreateTables(conn);
            Console.WriteLine("Database tables created successfully!");
            Console.WriteLine("Database connection successful!");

            // Demonstrates parameterized constructors and constructor chaining.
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

            HourlyEmployee employee2 = new HourlyEmployee(
                1002,
                "Jane",
                "Doe",
                "jane.doe@email.com",
                "252-555-0143",
                empAdd,
                22.50m,
                40m
            );

            CommissionEmployee employee3 = new CommissionEmployee(
                1003,
                "Michael",
                "Brown",
                "michael.brown@email.com",
                "252-555-0144",
                empAdd,
                0.10m,
                5000
            );

            List<Employee> employees = new List<Employee>();
            employees.Add(employee1);
            employees.Add(employee2);
            employees.Add(employee3);

            // Retrieve employee records from the database.
            List<Employee> databaseEmployees = db.GetAllEmployees(conn);

            if (databaseEmployees.Count == 0)
            {
                db.AddEmployee(conn, employee1);
                db.AddEmployee(conn, employee2);
                db.AddEmployee(conn, employee3);

                Console.WriteLine("Sample employees successfully added!");
            }
            else
            {
                Console.WriteLine("Employee records already exist in the database.");
            }

            // Retrieve employees after adding sample records.
            databaseEmployees = db.GetAllEmployees(conn);

            // Test updating the first employee.
            databaseEmployees[0].FirstName = "Updated John";
            databaseEmployees[0].Email = "updated.john@email.com";

            db.UpdateEmployee(conn, databaseEmployees[0]);

            // Retrieve employees after updating.
            databaseEmployees = db.GetAllEmployees(conn);

            // Test deleting the first employee.
            db.DeleteEmployee(conn, databaseEmployees[0].EmployeeID);

            // Retrieve employees after deleting.
            databaseEmployees = db.GetAllEmployees(conn);

            Console.WriteLine("\n---- Employees Retrieved From Database ----");

            foreach (Employee employee in databaseEmployees)
            {
                employee.ShowEmployeeInfo();
                Console.WriteLine();
            }
            Console.WriteLine("\n---- Employee Information ----");
            // Demonstrates polymorphism by calling the overridden ShowEmployeeInfo method.
            foreach (Employee employee in employees)
            {
                employee.ShowEmployeeInfo();
                Console.WriteLine();
            }

            // Demonstrates the IPayable interface and polymorphism through CalculateCompensation.
            List<IPayable> payableEmployees = new List<IPayable>();
            payableEmployees.Add(employee1);
            payableEmployees.Add(employee2);
            payableEmployees.Add(employee3);

            Console.WriteLine("\n---- Compensation Calculations using IPayable ----\n");
            foreach (IPayable employee in payableEmployees)
            {
                Console.WriteLine($"Compensation: {employee.CalculateCompensation():C}");
                Console.WriteLine();
            }

            conn.Close();
        }
    }
}