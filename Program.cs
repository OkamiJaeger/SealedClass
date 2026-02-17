
namespace SealedClass
{
    interface IEmployee
    {
        //Properties
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        //Methods
        public string Fullname();
        public double Pay();
    }

    internal class Program
    {    
        class Employee : IEmployee
        {
            public int Id { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }

            public Employee()
            {
                Id = 0;
                FirstName = string.Empty;
                LastName = string.Empty;
            }
            public Employee(int id, string firstName, string lastName)
            {
                Id = id;
                FirstName = firstName;
                LastName = lastName;
            }
            public string Fullname()
            {
                return FirstName + " " + LastName;
            }
            public virtual double Pay()
            {
                double salary;
                Console.WriteLine($"What is {this.Fullname()}'s weekly salary?");
                salary = double.Parse(Console.ReadLine());
                return salary;
            }

        }
        sealed class Executive : Employee
        {
            public string Title { get; set; }
            public double Salary { get; set; }

            public Executive() : base()
            {
                Title = string.Empty;
                Salary = 0;
            }
            public Executive(int id, string firstName, string lastName, string title) : base(id, firstName, lastName)
            {
                Title = title;
                Salary = 0;
            }
            public sealed override double Pay()
            {
                Console.WriteLine("What is this week's current profits?");
                double Profit = double.Parse(Console.ReadLine());
                Salary = Profit * .1;
                return Salary;
            }
        }
        static void Main(string[] args)
        {
            Employee Bill = new Employee(1, "Bill", "Bob");
            Console.WriteLine($"Name: {Bill.Fullname()}");
            double BillPay = Bill.Pay();
            Console.WriteLine($"Weekly Wage: {BillPay}");

            Executive Todd = new Executive(2, "Todd", "Howard","CEO");
            Console.WriteLine($"Name: {Todd.Fullname()}");
            double ToddPay = Todd.Pay();
            Console.WriteLine($"Weekly Wage: {ToddPay}");
        }
    }
}
