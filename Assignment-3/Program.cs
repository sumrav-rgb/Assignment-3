using System;

// ===== PART 1: Base Class =====
class BaseClass
{
    // A virtual method means child classes CAN override it
    public virtual bool IsValidated()
    {
        return false; // always returns false by default
    }
}

// ===== PART 2: Person Class (inherits from BaseClass) =====
class Person : BaseClass  // the colon means "Person inherits from BaseClass"
{
    // Two properties to store first and last name
    public string FirstName { get; set; }
    public string LastName { get; set; }

    // Constructor - runs when you create a new Person
    // "" means default value is empty string if nothing is passed
    public Person(string firstName = "", string lastName = "")
    {
        FirstName = firstName;
        LastName = lastName;
    }

    // Override means we are replacing the BaseClass version of IsValidated
    public override bool IsValidated()
    {
        // If FirstName is null, make it empty string
        if (FirstName == null) FirstName = "";

        // If LastName is null, make it empty string
        if (LastName == null) LastName = "";

        // Return true only if BOTH names have at least 1 character
        if (FirstName.Length > 0 && LastName.Length > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}

// ===== PART 3: Main Program =====
class Program
{
    static void Main(string[] args)
    {
        // bob has no name → IsValidated() returns False
        Person bob = new Person();
        Console.WriteLine(bob.IsValidated());

        // kim has both names → IsValidated() returns True
        Person kim = new Person("kim", "smith");
        Console.WriteLine(kim.IsValidated());
    }
}