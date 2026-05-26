//using System;
//class Program
//{
//    static void Main()
//    {
//        string stroka;
//        int chislo;
//        int summa = 0;
//        while (true)
//        {
//            stroka = Console.ReadLine();
//            if (stroka == "exit") break;
//            if (int.TryParse(stroka, out chislo))
//            {
//                if (chislo % 2 == 0) summa += chislo;
//            }
//            else
//            {
//                Console.WriteLine("ошибка: неверный формат");
//            }
//        }
//        Console.WriteLine("сумма четных: " + summa);
//    }
//}