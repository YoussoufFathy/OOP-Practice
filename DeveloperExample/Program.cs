namespace DeveloperExample
{
    class Developer
    {
        #region  Fields
        string name;
        int age;
        public string programmingLanguage;
        string position = ".Net Developer";
        decimal salary;
        string address;
        #endregion

        #region Bissness Logic

        public void Hire()
        {
            Console.WriteLine(name + " is hired as a developer.");
        }
        public void Evaluate()
        {
            Console.WriteLine(name + " is evaluating code.");
        }
        public void Pornote()
        {
            Console.WriteLine(name + " is writing a technical document.");
        }
        public void Code()
        {
            Console.WriteLine("Coding in " + programmingLanguage);
        }
        #endregion

        #region Getters and Setters

        public string GetPosition()
        {
            return position;
        }
        public string GetName()
        {
            return name;
        }
        public void SetName(string developerName)
        {
            if (developerName.Length < 2)
            {
                Console.WriteLine("Name must be at least 2 characters long.");
                return;
            }
            name = developerName;
        }
        public void SetAddress(string developerAddress)
        {
            address = developerAddress;
        }
        public string GetAddress()
        {
            return address;
        }
        public void SetAge(int developerAge)
        {
            if (developerAge < 18)
            {
                Console.WriteLine("Age must be at least 18.");
                return;
            }
            age = developerAge;
        }
        public int GetAge()
        {
            return age;
        }
        #endregion
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Developer myDeveloper = new Developer();
            Console.WriteLine("Enter the name of the developer:");
            myDeveloper.SetName(Console.ReadLine());
            Console.WriteLine("Enter the age of the developer:");
            myDeveloper.SetAge(Convert.ToInt32(Console.ReadLine()));
            Console.WriteLine("Enter the programming language of the developer:");
            myDeveloper.programmingLanguage = Console.ReadLine();
            myDeveloper.Hire();
            myDeveloper.Evaluate();
            myDeveloper.Pornote();
            myDeveloper.Code();
            Console.WriteLine("Developer's Position: " + myDeveloper.GetPosition());

        }
    }
}
