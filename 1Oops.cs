namespace Oops              
{
    public class Employee                        //  class
    {
        private int experience;                  // field
        public int Experience                    // property
        {
            get { return experience; }
            set { experience = value; }
        }
        public void calculateSalary()             // method
        {
            int salaray = Experience * 300000;
            Console.WriteLine("Salary of Employee is: {0}", salaray);       // {0} --> placeholder 
        }                                                                   // {1} --> placeholder for second value, and so on
    }

}