using System;

class Singleton
{
    private static Singleton _instance;

    private Singleton()
    {
        Console.WriteLine("Singleton instance created!");
    }

    public static Singleton Instance
    {
        get
        {
            if (_instance == null)
                _instance = new Singleton();
            return _instance;
        }
    }

    public void SayHello()
    {
        Console.WriteLine("Hello! I am the only Singleton instance.");
    }

    public static void Test()
    {
        var s1 = Singleton.Instance;
        s1.SayHello();

        var s2 = Singleton.Instance;
        s2.SayHello();

        Console.WriteLine();
        Console.WriteLine("Is this the same object?? " + Object.ReferenceEquals(s1, s2));


    }

}

//class Program
//{
//    static void Main()
//    {
//        Singleton.Test(); 
//    }
//}






