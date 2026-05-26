//using System;
//class Program
//{
//    static void Main()
//    {
//        int[,] massiv = { { 1, 2, 3 }, { -4, 5, 6 }, { 7, -8, 9 } };
//        bool naydeno = false;
//        int strokaIdx = 0;
//        int stolbecIdx = 0;
//        for (int i = 0; i < massiv.GetLength(0); i++)
//        {
//            for (int j = 0; j < massiv.GetLength(1); j++)
//            {
//                if (massiv[i, j] < 0)
//                {
//                    naydeno = true;
//                    strokaIdx = i;
//                    stolbecIdx = j;
//                    break;
//                }
//            }
//            if (naydeno) break;
//        }
//        if (naydeno) Console.WriteLine("индекс: [" + strokaIdx + ", " + stolbecIdx + "], значение: " + massiv[strokaIdx, stolbecIdx]);
//    }
//}