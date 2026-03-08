using System;

// Employee class with properties
public class Employee
{
    // Property for employee ID
    public int Id { get; set; }

    // Property for first name
    public string FirstName { get; set; } = "";

    // Property for last name
    public string LastName { get; set; } = "";

    // Overload the == operator
    public static bool operator ==(Employee emp1, Employee emp2)
    {
        // Compare employees by their Id
        return emp1.Id == emp2.Id;
    }

    // Overload the != operator (must be paired with ==)
    public static bool operator !=(Employee emp1, Employee emp2)
    {
        // Return the opposite of ==
        return !(emp1 == emp2);
    }

    // Override Equals method
    public override bool Equals(object obj)
    {
        if (obj is Employee employee)
        {
            return this.Id == employee.Id;
        }
        return false;
    }

    // Override GetHashCode method
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}