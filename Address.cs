/************************************
Name: Jacob B Muntz Jr
Date: 12/11/2026
Purpose: Defines composition class for the Employee class, which is for the manager.
This class demonstrates composition, as it directly provides information to the Employee class that can be reused.
************************************/

namespace Workforce_Manager_Project
{
    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }

        public Address(string street, string city, string state, string zip)
        {
            Street = street;
            City = city;
            State = state;
            ZipCode = zip;
        }

        //This demonstrates constructor overloading by allowing an address without a zip code.
        public Address(string street, string city, string state)
        {
            Street = street;
            City = city;
            State = state;
            ZipCode = string.Empty;
        }
    }
}