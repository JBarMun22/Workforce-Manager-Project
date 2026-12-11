/***************************************************
Name: Jacob B Muntz Jr
Date: 12/11/2026
Purpose: Interface used to implement CalculateCompensation
****************************************************/
namespace Workforce_Manager_Project
{
    public interface IPayable
    {
        // Requires implementing classes to provide their own compensation calculation.
        decimal CalculateCompensation();
    }
}