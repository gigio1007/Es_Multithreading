using System;
class Program
{
    static void Main(string[] args)
    {
        Thread t1 = new Thread(() => Salutami("Marco"));
        Thread t2 = new Thread(() => Salutami("Anna"));

        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();
        Console.WriteLine("Fine...");
    }

    public static void Salutami(string stringa)
    {
        for (int i = 0; i < 50; i++)
        {
            Console.WriteLine("Ciao " + stringa);
        }
    }
}
