using Properties;

namespace Properties
{
    class Developer
    {
        #region  Fields
        string Name;
        int _age;
        public string programmingLanguage;
        string _position = ".Net Developer";
        decimal salary;
        #endregion

        #region Bissness Logic

        public void Hire()
        {
            Console.WriteLine(Name + " is hired as a developer.");
        }
        public void Evaluate()
        {
            Console.WriteLine(Name + " is evaluating code.");
        }
        public void Pornote()
        {
            Console.WriteLine(Name + " is writing a technical document.");
        }
        public void Code()
        {
            Console.WriteLine("Coding in " + programmingLanguage);
        }
        #endregion

        #region Getters and Setters
        public int Age
        {
            set
            {
                if (value < 18)
                {
                    Console.WriteLine("Age must be at least 18.");
                    return;
                }
                _age = value;
            }
            get { return _age; }
        }
        public string Position()
        {
            return _position;
        }
        public string name
        {
            get { return Name; }
            set
            {
                if (value.Length < 2)
                {
                    Console.WriteLine("Name must be at least 2 characters long.");
                    return;
                }
                Name = value;
            }
        }

        public string address { get; set; }


        #endregion
    }
}
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Developer myDeveloper = new Developer();
        Console.WriteLine("Enter the name of the developer:");
        myDeveloper.name = Console.ReadLine();
        Console.WriteLine("Enter the age of the developer:");
        myDeveloper.Age = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the programming language of the developer:");
        myDeveloper.programmingLanguage = Console.ReadLine();
        myDeveloper.Hire();
        myDeveloper.Evaluate();
        myDeveloper.Pornote();
        myDeveloper.Code();
        Console.WriteLine("Developer's Position: " + myDeveloper.Position());
    }
}

