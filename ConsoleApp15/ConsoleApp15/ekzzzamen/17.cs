//using System;
//interface IReadable { void ReadData(); }
//interface IWritable { void WriteData(string data); }
//class SmartDocument : IReadable, IWritable
//{
//    public void ReadData() { Console.WriteLine("чтение данных"); }
//    public void WriteData(string data) { Console.WriteLine("запись: " + data); }
//}
//class Program
//{
//    static void Main()
//    {
//        SmartDocument doc = new SmartDocument();
//        ((IReadable)doc).ReadData();
//        ((IWritable)doc).WriteData("текст");
//    }
//}