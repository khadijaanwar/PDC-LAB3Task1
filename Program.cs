using System;
using System.Threading;

class Fruit
{
    public string Name { get; set; }
    public int SleepTime { get; set; }  
    public Fruit(string name, int sleepTime)
    {
        Name = name;
        SleepTime = sleepTime;
    }
    public void Run()
    {
        for (int i = 1; i <= 3; i++)
        {
            Thread.Sleep(SleepTime * 1000); 
            Console.WriteLine($"{DateTime.Now:HH:mm:ss} - {Name} - Loop {i}");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Fruit fruit1 = new Fruit("Apple", 1);
        Fruit fruit2 = new Fruit("Banana", 2);
        Fruit fruit3 = new Fruit("Cherry", 3);

        Thread thread1 = new Thread(fruit1.Run);
        Thread thread2 = new Thread(fruit2.Run);
        Thread thread3 = new Thread(fruit3.Run);

        thread1.Start();
        thread2.Start();
        thread3.Start();

        thread1.Join();
        thread2.Join();
        thread3.Join();

        Console.WriteLine("All threads finished.");
    }
}
