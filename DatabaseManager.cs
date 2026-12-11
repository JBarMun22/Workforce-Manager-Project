/***************************************************
Name: Jacob B Muntz Jr
Date: 12/11/2026
Purpose: Manages database connections and employee records.
****************************************************/

using System;
using System.Data.SQLite;
using System.Collections.Generic;

namespace Workforce_Manager_Project
{
    public class DatabaseManager
    {
        // Stores the location of the SQLite database file.
        private string connectionString = @"Data Source=WorkforceManager.db";

        // Opens a connection to the SQLite database.
        public SQLiteConnection Connect()
        {
            string cs = connectionString;
            SQLiteConnection conn = new SQLiteConnection(cs);

            try
            {
                conn.Open();
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return conn;
        }

        // Creates the Addresses and Employees tables if they do not already exist.
        public void CreateTables(SQLiteConnection connect)
        {
            // Create the Addresses table.
            string addressTable = @"
                CREATE TABLE IF NOT EXISTS Addresses (
                    AddressID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Street TEXT NOT NULL,
                    City TEXT NOT NULL,
                    State TEXT NOT NULL,
                    ZipCode TEXT
                );";
        SQLiteCommand cmd = connect.CreateCommand();
        cmd.CommandText = addressTable;
        cmd.ExecuteNonQuery();
            // Create the Employees table.
            string employeeTable = @"
                CREATE TABLE IF NOT EXISTS Employees (
                    EmployeeID INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Email TEXT NOT NULL,
                    PhoneNumber TEXT NOT NULL,
                    EmployeeType TEXT NOT NULL,
                    AddressID INTEGER NOT NULL,
                    AnnualSalary NUMERIC,
                    HourlyRate NUMERIC,
                    HoursWorked NUMERIC,
                    CommissionRate NUMERIC,
                    SalesGenerated NUMERIC,
                    FOREIGN KEY (AddressID) REFERENCES Addresses(AddressID)
                );";
        cmd.CommandText = employeeTable;
        cmd.ExecuteNonQuery();
        }

        // Adds an employee and their address information to the database.
        // Uses type checking to retrieve compensation information from derived employee classes.
        public void AddEmployee(SQLiteConnection connect, Employee employee)
        {
            string addressQuery = @"INSERT INTO Addresses (Street, City, State, ZipCode) VALUES (@Street, @City, @State, @ZipCode);";
            SQLiteCommand cmd = connect.CreateCommand();
            cmd.CommandText = addressQuery;
            cmd.Parameters.AddWithValue("@Street", employee.EmployeeAddress.Street);
            cmd.Parameters.AddWithValue("@City", employee.EmployeeAddress.City);
            cmd.Parameters.AddWithValue("@State", employee.EmployeeAddress.State);
            cmd.Parameters.AddWithValue("@ZipCode", employee.EmployeeAddress.ZipCode);
            cmd.ExecuteNonQuery();
            int addressID = (int)connect.LastInsertRowId;

            string employeeQuery = @"INSERT INTO Employees (FirstName, LastName, Email, PhoneNumber, EmployeeType, AddressID," +
            " AnnualSalary, HourlyRate, HoursWorked, CommissionRate, SalesGenerated)" +
            " VALUES (@FirstName, @LastName, @Email, @PhoneNumber, @EmployeeType, @AddressID, @AnnualSalary, @HourlyRate,"
            + " @HoursWorked, @CommissionRate, @SalesGenerated);";

            string employeeType = "";
            if (employee is SalariedEmployee)
            {
                employeeType = "Salaried";
            }
            else if (employee is HourlyEmployee)
            {
                employeeType = "Hourly";
            }
            else if (employee is CommissionEmployee)
            {
                employeeType = "Commission";
            }
            decimal annualSalary = 0;
            decimal hourlyRate = 0;
            decimal hoursWorked = 0;
            decimal commissionRate = 0;
            decimal salesGenerated = 0;

            if (employee is SalariedEmployee)
            {
                SalariedEmployee salaried = (SalariedEmployee)employee;
                annualSalary = salaried.AnnualSalary;
            }
            else if (employee is HourlyEmployee)
            {
                HourlyEmployee hourly = (HourlyEmployee)employee;
                hourlyRate = hourly.HourlyRate;
                hoursWorked = hourly.HoursWorked;
            }
            else if (employee is CommissionEmployee)
            {
                CommissionEmployee commission = (CommissionEmployee)employee;
                commissionRate = commission.CommissionRate;
                salesGenerated = commission.SalesGenerated;
            }
            SQLiteCommand employeeCmd = connect.CreateCommand();
            employeeCmd.CommandText = employeeQuery;
            employeeCmd.Parameters.AddWithValue("@FirstName", employee.FirstName);
            employeeCmd.Parameters.AddWithValue("@LastName", employee.LastName);
            employeeCmd.Parameters.AddWithValue("@Email", employee.Email);
            employeeCmd.Parameters.AddWithValue("@PhoneNumber", employee.PhoneNumber);
            employeeCmd.Parameters.AddWithValue("@EmployeeType", employeeType);
            employeeCmd.Parameters.AddWithValue("@AddressID", addressID);
            employeeCmd.Parameters.AddWithValue("@AnnualSalary", annualSalary);
            employeeCmd.Parameters.AddWithValue("@HourlyRate", hourlyRate);
            employeeCmd.Parameters.AddWithValue("@HoursWorked", hoursWorked);
            employeeCmd.Parameters.AddWithValue("@CommissionRate", commissionRate);
            employeeCmd.Parameters.AddWithValue("@SalesGenerated", salesGenerated);
            
            employeeCmd.ExecuteNonQuery();
        }

        // Retrieves all employee records and their associated addresses.
        // Reconstructs the appropriate employee objects based on their employment type.
        public List<Employee> GetAllEmployees(SQLiteConnection connect)
        {
            List<Employee> employees = new List<Employee>();
            string query = "SELECT * FROM Employees " +
            "INNER JOIN Addresses ON Employees.AddressID = Addresses.AddressID;";
            SQLiteCommand cmd = connect.CreateCommand();
            cmd.CommandText = query;
            SQLiteDataReader reader = cmd.ExecuteReader();
            while(reader.Read())
            {
                int employeeID = Convert.ToInt32(reader["EmployeeID"]);
                string firstName = Convert.ToString(reader["FirstName"]);
                string lastName = Convert.ToString(reader["LastName"]);
                string email = Convert.ToString(reader["Email"]);
                string phoneNumber = Convert.ToString(reader["PhoneNumber"]);
                string street = Convert.ToString(reader["Street"]);
                string city = Convert.ToString(reader["City"]);
                string state = Convert.ToString(reader["State"]);
                string zipCode = Convert.ToString(reader["ZipCode"]);

                Address address = new Address(street, city, state, zipCode);
                string employeeType = Convert.ToString(reader["EmployeeType"]);

                if (employeeType == "Salaried")
                {
                    decimal annualSalary = Convert.ToDecimal(reader["AnnualSalary"]);

                    employees.Add(new SalariedEmployee(
                        employeeID, firstName, lastName, email, phoneNumber,
                        address, annualSalary));
                }
                else if (employeeType == "Hourly")
                {
                    decimal hourlyRate = Convert.ToDecimal(reader["HourlyRate"]);
                    decimal hoursWorked = Convert.ToDecimal(reader["HoursWorked"]);

                    employees.Add(new HourlyEmployee(
                        employeeID, firstName, lastName, email, phoneNumber,
                        address, hourlyRate, hoursWorked));
                }
                else if (employeeType == "Commission")
                {
                    decimal commissionRate = Convert.ToDecimal(reader["CommissionRate"]);
                    decimal salesGenerated = Convert.ToDecimal(reader["SalesGenerated"]);

                    employees.Add(new CommissionEmployee(
                    employeeID, firstName, lastName, email, phoneNumber,
                    address, commissionRate, salesGenerated));
                }
            }
            reader.Close();
            return employees;
        }

        // Updates an employee's personal information, address, and compensation details.
        // Uses type checking to retrieve the correct compensation information.
        public void UpdateEmployee(SQLiteConnection connect, Employee employee)
        {
            string query = "UPDATE Employees SET " +
                "FirstName = @FirstName, " +
                "LastName = @LastName, " +
                "Email = @Email, " +
                "PhoneNumber = @PhoneNumber " +
                "WHERE EmployeeID = @EmployeeID;";
            SQLiteCommand cmd = connect.CreateCommand();
            cmd.CommandText = query;
            cmd.Parameters.AddWithValue("@FirstName", employee.FirstName);
            cmd.Parameters.AddWithValue("@LastName", employee.LastName);
            cmd.Parameters.AddWithValue("@Email", employee.Email);
            cmd.Parameters.AddWithValue("@PhoneNumber", employee.PhoneNumber);
            cmd.Parameters.AddWithValue("@EmployeeID", employee.EmployeeID);
            int rowsAffected = cmd.ExecuteNonQuery();
            if (rowsAffected == 0)
            {
                Console.WriteLine("Employee not found.");
                return;
            }

            string addressQuery = "UPDATE Addresses SET " +
            "Street = @Street, " +
            "City = @City, " +
            "State = @State, " +
            "ZipCode = @ZipCode " +
            "WHERE AddressID = (SELECT AddressID FROM Employees " +
            "WHERE EmployeeID = @EmployeeID);";
            SQLiteCommand addressCmd = connect.CreateCommand();
            addressCmd.CommandText = addressQuery;
            addressCmd.Parameters.AddWithValue("@Street", employee.EmployeeAddress.Street);
            addressCmd.Parameters.AddWithValue("@City", employee.EmployeeAddress.City);
            addressCmd.Parameters.AddWithValue("@State", employee.EmployeeAddress.State);
            addressCmd.Parameters.AddWithValue("@ZipCode", employee.EmployeeAddress.ZipCode);
            addressCmd.Parameters.AddWithValue("@EmployeeID", employee.EmployeeID);
            addressCmd.ExecuteNonQuery();

            string compensationQuery = "UPDATE Employees SET " +
            "AnnualSalary = @AnnualSalary, " +
            "HourlyRate = @HourlyRate, " +
            "HoursWorked = @HoursWorked, " +
            "CommissionRate = @CommissionRate, " +
            "SalesGenerated = @SalesGenerated " +
            "WHERE EmployeeID = @EmployeeID;";
            decimal annualSalary = 0;
            decimal hourlyRate = 0;
            decimal hoursWorked = 0;
            decimal commissionRate = 0;
            decimal salesGenerated = 0;

            if(employee is SalariedEmployee)
            {
                SalariedEmployee salaried = (SalariedEmployee)employee;
                annualSalary = salaried.AnnualSalary;
            }
            else if(employee is HourlyEmployee)
            {
                HourlyEmployee hourly = (HourlyEmployee)employee;
                hourlyRate = hourly.HourlyRate;
                hoursWorked = hourly.HoursWorked;
            }
            else if(employee is CommissionEmployee)
            {
                CommissionEmployee commission = (CommissionEmployee)employee;
                commissionRate = commission.CommissionRate;
                salesGenerated = commission.SalesGenerated;
            }
            SQLiteCommand compensationCmd = connect.CreateCommand();
            compensationCmd.CommandText = compensationQuery;
            compensationCmd.Parameters.AddWithValue("@AnnualSalary", annualSalary);
            compensationCmd.Parameters.AddWithValue("@HourlyRate", hourlyRate);
            compensationCmd.Parameters.AddWithValue("@HoursWorked", hoursWorked);
            compensationCmd.Parameters.AddWithValue("@CommissionRate", commissionRate);
            compensationCmd.Parameters.AddWithValue("@SalesGenerated", salesGenerated);
            compensationCmd.Parameters.AddWithValue("@EmployeeID", employee.EmployeeID);
            compensationCmd.ExecuteNonQuery();
            Console.WriteLine("Employee information updated successfully!");
        }

        // Deletes an employee and their associated address from the database.
        public void DeleteEmployee(SQLiteConnection connect, int employeeID)
        {
            string query = "SELECT AddressID FROM Employees WHERE EmployeeID = @EmployeeID;";
            SQLiteCommand cmd = connect.CreateCommand();
            cmd.CommandText = query;
            cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
            object result = cmd.ExecuteScalar();
            if (result == null)
            {
                Console.WriteLine("Employee not found.");
                return;
            }
            int addressID = Convert.ToInt32(result);
            string employeeQuery = "DELETE FROM Employees WHERE EmployeeID = @EmployeeID;";
            SQLiteCommand employeeCmd = connect.CreateCommand();
            employeeCmd.CommandText = employeeQuery;
            employeeCmd.Parameters.AddWithValue("@EmployeeID", employeeID);
            employeeCmd.ExecuteNonQuery();
            string addressQuery = "DELETE FROM Addresses WHERE AddressID = @AddressID;";
            SQLiteCommand addressCmd = connect.CreateCommand();
            addressCmd.CommandText = addressQuery;
            addressCmd.Parameters.AddWithValue("@AddressID", addressID);
            addressCmd.ExecuteNonQuery();
            Console.WriteLine("Employee successfully deleted!");
        }
    }
}