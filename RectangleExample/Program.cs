using System.Drawing;

namespace RectangleExample
{
    class Rectangle
    {

        public double length;
        public double width;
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
                DoSomeThing();

            }
            static void DoSomeThing()
            {
                Rectangle myRectangle1 = new Rectangle();
                Console.WriteLine("Enter the length of the rectangle:");
                myRectangle1.length = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Enter the width of the rectangle:");
                myRectangle1.width = Convert.ToDouble(Console.ReadLine());
                myRectangle1.CalculateArea();
                myRectangle1.CalculatePerimeter();
            }
        }
    }
}