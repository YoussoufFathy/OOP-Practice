namespace RectangleWithProperties
{
    class Rectangle
    {
        public Rectangle()
        {
            length = 1;
            width = 1;
            Console.WriteLine("Default constructor called. Length and width set to 1.");
        }
        public Rectangle(double Length)
        {
            this.length = Length;
            width = 1;
            Console.WriteLine("Parameterized constructor called. Width set to 1.");
        }
        public Rectangle(double Length, double Width)
        {
            this.length = Length;
            this.width = Width;
            Console.WriteLine("Parameterized constructor called. Length and width set.");
        }
        public Rectangle(Rectangle values)
        {
            this.length = values.length;
            this.width = values.width;
            Console.WriteLine("Copy constructor called. Length and width copied.");
        }
        public double length { get; set; }
        double _width;

        public double width
        {
            get { return _width; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Width cannot be negative.");
                }
                _width = value;
            }
        }
        public double CalculateArea()
        {
            return length * width;
        }
        public double CalculatePerimeter()
        {
            return 2 * (length + width);
        }
        ~Rectangle ()
        {
            width=0;
            length = 0;
        }
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Hello, World!");
                Rectangle myRectangle = new Rectangle();
                Console.WriteLine("Enter the length of the rectangle:");
                myRectangle.length = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Enter the width of the rectangle:");
                myRectangle.width = Convert.ToDouble(Console.ReadLine());
                myRectangle.CalculateArea();
                myRectangle.CalculatePerimeter();

                Rectangle myRectangle2 = new Rectangle(5);
                Console.WriteLine("Enter the width of the rectangle:");
                myRectangle2.width = Convert.ToDouble(Console.ReadLine());
                myRectangle2.CalculateArea();
                myRectangle2.CalculatePerimeter();

                Rectangle myRectangle3 = new Rectangle(4, 6);
                myRectangle3.CalculateArea();
                myRectangle3.CalculatePerimeter();

                Rectangle myRectangle4 = new Rectangle(myRectangle);
                myRectangle4.CalculateArea();
                myRectangle4.CalculatePerimeter();

                myRectangle=new Rectangle();
                myRectangle.length = 10;
                myRectangle.width = 5;
                Console.WriteLine($"Area of myRectangle: {myRectangle.CalculateArea()}");
                Console.WriteLine($"Perimeter of myRectangle: {myRectangle.CalculatePerimeter()}");


            }
        }
    }
}
