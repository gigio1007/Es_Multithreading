using System;
class Program
{
    static void Main(string[] args)
    {
        Thread tA = new Thread(SalutoDaA);
        Thread tB = new Thread(SalutoDaB);

        tA.Start();
        tB.Start();
        tA.Join();
        tB.Join();
        Console.WriteLine("Fine...");
    }

    public static void SalutoDaA()
    {
        for (int i = 0; i < 50; i++)
        {
            Console.WriteLine("Ciao da A!");
        }
    }
    public static void SalutoDaB()
    {
        for (int i = 0; i < 50; i++)
        {
            Console.WriteLine("Ciao da B!");
        }
    }
}