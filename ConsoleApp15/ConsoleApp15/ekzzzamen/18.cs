//using System;
//class Program
//{
//    static void Main()
//    {
//        string[] data = { "10", "0", "abc", "5" };
//        ConvertAndDivide(data);
//    }
//    static void ConvertAndDivide(string[] data)
//    {
//        int uspekh = 0;
//        try
//        {
//            for (int i = 0; i <= data.Length; i++)
//            {
//                try
//                {
//                    int chislo = int.Parse(data[i]);
//                    int res = 100 / chislo;
//                    Console.WriteLine("результат: " + res);
//                    uspekh++;
//                }
//                catch (FormatException) { Console.WriteLine("ошибка: неверный тип"); }
//                catch (DivideByZeroException) { Console.WriteLine("ошибка: деление на ноль"); }
//            }
//        }
//        catch (IndexOutOfRangeException) { Console.WriteLine("ошибка: выход за границу"); }
//        finally { Console.WriteLine("успешно обработано: " + uspekh); }
//    }
//}