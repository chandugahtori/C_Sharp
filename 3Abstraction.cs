namespace Abstraction
{
    public class Employee
    {
        public int Experience { get; set; }
        public void calculateSalary()
        {
            int salary = Experience * 300000;
            Console.WriteLine("Salary of Employee is: {0}", salary);
        }
        public abstract void calculateBonus();
    }

    public class permanentEmployee : Employee 
    {
        public override void calculateBonus()
        {
            int bonus = Experience * 50000;
            Console.WriteLine("Bonus of Employee is: {0}", bonus);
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
*/