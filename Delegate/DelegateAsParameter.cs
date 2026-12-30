using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Delegate {
    public delegate int Mydelegate(int x, int y);
    public class DelegateAsParameter{
    
    public void Calculate(int x,int y,Mydelegate d)
    {
            Console.WriteLine(d(x, y));
    }
    public int Add(int x,int y)
    {
        return x + y;
    }
    public int Sub(int x,int y)
    {
        return x - y;
    }
    
    public static void Main()
    {
          DelegateAsParameter d=new DelegateAsParameter();
            Mydelegate md ;
            md = d.Add;
            d.Calculate(10, 20, md);
            md = d.Sub;
            d.Calculate(10, 20, md);
    }
    }
}
