namespace Inheritance
{
    public class Employee
    {
        public int Experience { get; set; }
        public void calculateSalary()
        {
            int salary = Experience * 300000;
            Console.WriteLine("Salary of Employee is: {0}", salary);
        }
    }

    public class permanentEmployee : Employee                   // derived class
    {
        // no method or property is defined here, but it inherits from Employee
    }

}






/*
Inheritance -->
means creating a parent child relatonship between two or more classes, where child will autometically inherit all 
the properties and methods of parent class.
inheritance is good for reusablity and Abstraction.

Types -->
1. Single Inheritance --> when a child class inherits from only one parent class.
2. Multiple Inheritance --> when a child class inherits from more than one parent class.
3. Multilevel Inheritance --> when a child class inherits from a parent class, and then another child class inherits from that child class.
4. Hierarchical Inheritance --> when multiple child classes inherit from a single parent class.




SEALED class -->
To prevent a class from being inherited, we can use the sealed keyword. A sealed class cannot be used as a base class for any other 
class. This is useful when you want to restrict the inheritance of a class and ensure that it cannot be extended further.
*/