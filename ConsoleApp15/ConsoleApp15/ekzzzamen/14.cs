//using System;
//class Counter
//{
//    private static int _value;
//    private static int _id;
//    public static int CounterId { get { return _id; } set { if (_id == 0) _id = value; } }
//    public static void Increment() { _value++; }
//    public static int GetValue() { return _value; }
//}
//class Program
//{
//    static void Main()
//    {
//        Counter.CounterId = 1;
//        Counter.Increment();
//        Console.WriteLine(Counter.GetValue());
//        Counter.Increment();
//        Console.WriteLine(Counter.GetValue());
//    }
//}