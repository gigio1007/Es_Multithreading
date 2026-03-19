using System;
class Program
{
    static void Main(string[] args)
    {
        Thread t1 = new Thread(() => StampaNumeri(50));

        t1.Start();
        t1.Join();
        Console.WriteLine("Fine...");
    }

    public static void StampaNumeri(int numero)
    {
        for (int i = 1; i <= numero; i++)
        {
            Console.WriteLine(i);
        }
    }
}
