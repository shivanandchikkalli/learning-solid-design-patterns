using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Principles
{
    // Voilation
    public class Rectangle
    {
        public int Width { get; set; }

        public int Height { get; set; }

        public Rectangle()
        {
            
        }

        public Rectangle(int width, int height)
        {
            Width = width;
            Height = height;
        }
    }

    public class Square : Rectangle
    {
        public new int Width
        {
            get { return base.Width; }
            set
            {
                base.Width = base.Height = value;
            }
        }

        public new int Height
        {
            get { return base.Height; }
            set
            {
                base.Height = base.Width = value;
            }
        }
    }

    public static class Demo
    {
        public static int Area(Rectangle rectangle)
        {
            return rectangle.Width * rectangle.Height;
        }
        public static void Sample()
        { 
            var rc = new Rectangle(5, 10);
            Console.WriteLine($"Area of rectangle : {Area(rc)}"); // Area of rectangle : 50

            var sq = new Square();
            sq.Width = 7;
            Console.WriteLine($"Area of square : {Area(sq)}"); // Area of square : 49


            // Violation of LSP
            Rectangle r = new Square();
            r.Width = 4;
            Console.WriteLine($"Area of square : {Area(r)}"); // Area of square : 16  expected 4*4=16 but got 4*0=0
            // The Area method behaves incorrectly when passed a Square instance as a Rectangle.
            // This is because the Square class overrides the Width and Height properties in a way that breaks the expected behavior of a Rectangle.
            // This violates the Liskov Substitution Principle,
            // which states that objects of a superclass should be replaceable with objects of a subclass without affecting the correctness of the program.

            // To fix this issue, mark Width and Height in Rectangle as virtual and override them in Square without using 'new' keyword.
        }
    }

    // ---------------------------------------------------------------------------------------------------


    public class RectangleFixed
    {
        public virtual int Width { get; set; }

        public virtual int Height { get; set; }

        public RectangleFixed()
        {

        }

        public RectangleFixed(int width, int height)
        {
            Width = width;
            Height = height;
        }
    }

    public class SquareFixed : RectangleFixed
    {
        public override int Width
        {
            get { return base.Width; }
            set
            {
                base.Width = base.Height = value;
            }
        }

        public override int Height
        {
            get { return base.Height; }
            set
            {
                base.Height = base.Width = value;
            }
        }
    }

    public static class DemoFixed
    {
        public static int Area(RectangleFixed rectangle)
        {
            return rectangle.Width * rectangle.Height;
        }
        public static void Sample()
        {
            var rc = new RectangleFixed(5, 10);
            Console.WriteLine($"Area of rectangle : {Area(rc)}"); // Area of rectangle : 50

            var sq = new SquareFixed();
            sq.Width = 7;
            Console.WriteLine($"Area of square : {Area(sq)}"); // Area of square : 49


            RectangleFixed r = new SquareFixed();
            r.Width = 4;
            Console.WriteLine($"Area of square : {Area(r)}"); // Area of square : 16  expected 4*4=16 and got 4*4=16
            // The Area method now behaves correctly when passed a SquareFixed instance as a RectangleFixed.
            // This adheres to the Liskov Substitution Principle,
            // which states that objects of a superclass should be replaceable with objects of a subclass without affecting the correctness of the program.
        }
    }
}
