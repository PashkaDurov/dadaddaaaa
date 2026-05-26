//using System;
//class Program
//{
//    static void Main()
//    {
//        int[] massiv = { 1, 2, 3, 4, 5 };
//        int dlina = massiv.Length;
//        for (int i = 0; i < dlina / 2; i++)
//        {
//            int vremya = massiv[i];
//            massiv[i] = massiv[dlina - 1 - i];
//            massiv[dlina - 1 - i] = vremya;
//        }
//        foreach (int x in massiv) Console.Write(x + " ");
//    }
//}