using System;

class Program
{
    static void Main()
    {
        // Create first Employee object
        Employee employee1 = new Employee
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe"
        };

        // Create second Employee object
        Employee employee2 = new Employee
        {
            Id = 1,
            FirstName = "Jane",
            LastName = "Smith"
        };

        // Compare the two employees using overloaded ==
        bool result = employee1 == employee2;

        // Display the comparison result
        Console.WriteLine("Are the employees equal? " + result);

        Console.ReadKey();
    }
}
