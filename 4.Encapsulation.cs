namespace Encapsulation
{
    public class Employee
    {
        private int experience; // private field (cannot be accessed directly from outside the class)
        public int Experience // public property (can be accessed from outside the class)
        {
            get { return experience; } // getter method (to get the value of private field)
            set { experience = value; } // setter method (to set the value of private field)
        }
        Console.WriteLine("Salary of Employee is: {0}", Experience * 300000);
        }
    }
        
    }


/*
Encapsulation --> means wrapping of data and methods/properties into a single unit. (now it can't be accessed directly from outside
the class, it can be accessed only through methods/properties of that class).

Properties are special methods only(because they do only one thing and that is getting or 
setting the value of a private field) and used to achieve encapsulation in C#.


*/