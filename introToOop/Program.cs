namespace introToOop
{
    internal class Program
    {
        class dog
        {
            public string name;
            public int age;
            public string breed;
            public void bark()
            {
                Console.WriteLine("Woof!");
            }
        }
        
        class Bird
        {
            public string name;
            public int age;
            public string species;
            public void chirp()
            {
                Console.WriteLine("Chirp!");
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            dog myDog = new dog();
            myDog.name = "Buddy";
            myDog.age = 3;
            myDog.breed = "Golden Retriever";
            myDog.bark();

            Bird myBird = new Bird();
            myBird.name = "Tweety";
            myBird.age = 1;
            myBird.species = "Canary";
            myBird.chirp();

        }
    }
}
