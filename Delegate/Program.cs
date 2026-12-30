//Question-1
public delegate void MyDelegate();//Declareing Delegate
public class Program
{
    public static void Main()
        
    {
        Program p = new Program();
        MyDelegate d=new MyDelegate(p.SayHello);//Instantiating delegate
        d();
    }
    public void SayHello()
    {
        Console.WriteLine("Hello");
    }
}
