namespace Abstraction
{
    public abstract class Employee  // abstract class (cannot be instantiated)
    {
        public int Experience { get; set; }
        public void calculateSalary()
        {
            int salary = Experience * 300000;
            Console.WriteLine("Salary of Employee is: {0}", salary);
        }
        public abstract void calculateBonus(); // abstract method (no implementation)
        public virtual void welcome() // virtual method (can be overridden in derived class)
        {
            Console.WriteLine("Welcome to the company!");
        }
    }

    public class permanentEmployee : Employee 
    {
        public override void calculateBonus() // overriding the abstract method
        {
            int bonus = Experience * 50000;
            Console.WriteLine("Bonus of Employee is: {0}", bonus);
        }

        public override void welcome() // overriding the virtual method
        {
            Console.WriteLine("Welcome to the company! You are a Labour.");
        }
    }

}



/*
Abstraction -->
means showing only required thing and hide the background details. 
In C#, abstraction is achieved using abstract classes and interfaces. 
An abstract class can have both abstract methods (without implementation) and concrete methods (with implementation).
An interface can only have abstract methods (without implementation).


here we use two keywords to achieve abstraction in C#:
1. abstract --> used to declare an abstract class or an abstract method. 
    (An abstract class cannot be instantiated, and an abstract method must be implemented in a derived class.)
    (here parent class tells functionality but not implementation, child class will provide implementation of that functionality).
2. virtual --> used to declare a method that can be overridden in a derived class. 
    (child class can provide its own implementation of the method)
3. override --> used to provide the implementation of an abstract method in a derived class.


Interface -->
An interface is a contract that defines a set of methods and properties that a class must implement.
IList                           // List is a collection of objects that can be accessed by index. It allows duplicate elements and maintains the order of insertion.
ICollection                     // to store, and manage multiple values or objects in a single variable.
IEnumerable                     
IEnumerable<T>
ICollection<T>
IList<T>
*/