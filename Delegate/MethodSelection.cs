using System;
using System.Collections.Generic;
using System.Text;

namespace Delegate
{
    public delegate int Operation(int x);
    public class MethodSelection
    {

        public static int Square(int x)
        {
            return x * x;
        }
        public static int Cube(int x)
        {
            return x * x * x;
        }
       
           public static void Main()
        {
            Operation o;

            o = Square;
            Console.WriteLine(o(3));

            o = Cube;
            Console.WriteLine(o(3));
        }
    }
    
}
