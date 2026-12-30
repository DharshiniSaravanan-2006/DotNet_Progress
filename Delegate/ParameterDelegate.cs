using System;
using System.Collections.Generic;
using System.Text;

namespace Delegate
{
    public delegate int Sum(int a, int b);//declaration
    public class ParameterDelegate
    {
        public static void Main()
        {
            Sum s;
            s = Add;
            int res = s(8, 9);
            Console.WriteLine(res);
        }

        public static int Add(int x, int y)
        {
            {
                return x + y;
            }
        }
    }
}
