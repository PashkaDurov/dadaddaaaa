//using System;
//class Program
//{
//    static void Main()
//    {
//        int m = int.Parse(Console.ReadLine());
//        int n = int.Parse(Console.ReadLine());
//        for (int i = m; i <= n; i++)
//        {
//            int schetchik = 0;
//            int limit = (int)Math.Sqrt(i);
//            for (int d = 1; d <= limit; d++)
//            {
//                if (i % d == 0)
//                {
//                    if (d * d == i) schetchik++;
//                    else schetchik += 2;
//                }
//            }
//            if (schetchik == 3) Console.WriteLine(i);
//        }
//    }
//}