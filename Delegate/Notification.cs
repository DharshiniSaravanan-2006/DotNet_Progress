using System;
using System.Collections.Generic;
using System.Text;

namespace Delegate
{
    public delegate string MessageHandler(string Message);
    public class Notification
    {
        public void Notify(String message,MessageHandler h)
        {
        Console.WriteLine(h(message));
        }
    public static string SendWhatsApp(string message)
    {
        return message+"Message from Whatsapp";
    }
    public static string SendSMS(string message)
    {
            return message + "Message from SMS";
    }
    public static string SendEmail(string message)
    {
            return message + "Message from Email";
    }
   
    public static void Main()
    {       Notification n=new Notification();
            MessageHandler m;
            m = SendEmail;
            n.Notify("Hello", m);
            m = SendSMS;
            n.Notify("Hello", m);
            m = SendWhatsApp;
            n.Notify("Hello", m);


        }
    }

}
