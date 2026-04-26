using System;

namespace InterfaceAssignment
{
    // Step 1: Create an interface called IQuittable
    // An interface only defines what methods a class MUST have
    interface IQuittable
    {
        // This method does not have a body (no code here)
        // Any class that uses this interface must implement this method
        void Quit();
    }

    // Step 2: Create Employee class and inherit from IQuittable
    // The ":" symbol means the class is inheriting from the interface
    class Employee : IQuittable
    {
        // Property for Employee ID
        public int Id { get; set; }

        // Property for First Name
        public string FirstName { get; set; }

        // Property for Last Name
        public string LastName { get; set; }

        // Step 3: Implement the Quit() method from the interface
        // This is REQUIRED because Employee implements IQuittable
        public void Quit()
        {
            // This is what happens when Quit() is called
            Console.WriteLine(FirstName + " " + LastName + " has quit the job.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Step 4: Create an object of type IQuittable
            // This is polymorphism — the object is treated as the interface type
            IQuittable employee = new Employee()
            {
                Id = 1,
                FirstName = "Ziad",
                LastName = "Alzayed"
            };

            // Step 5: Call the Quit() method using the interface reference
            employee.Quit();

            // Keeps console window open
            Console.ReadLine();
        }
    }
}