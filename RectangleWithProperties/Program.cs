namespace RectangleWithProperties
{
    class Rectangle
    {
        public Rectangle()
        {
            length = 1;
            width = 1;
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

                Rectangle myRectangle2 = new Rectangle();
                Console.WriteLine("Enter the length of the rectangle:");
                myRectangle2.length = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Enter the width of the rectangle:");
                myRectangle2.width = Convert.ToDouble(Console.ReadLine());
                myRectangle2.CalculateArea();
                myRectangle2.CalculatePerimeter();

                Rectangle myRectangle3 = new Rectangle();
                Console.WriteLine("Enter the length of the rectangle:");
                myRectangle3.length = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Enter the width of the rectangle:");
                myRectangle3.width = Convert.ToDouble(Console.ReadLine());
                myRectangle3.CalculateArea();
                myRectangle3.CalculatePerimeter();

            }
        }
    }
}
