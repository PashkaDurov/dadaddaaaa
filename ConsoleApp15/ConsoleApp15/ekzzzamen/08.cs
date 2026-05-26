//using System;
//class Program
//{
//    static void Main()
//    {
//        int[] massiv1 = { 1, 2, 3, 4, 3, 2, 1 };
//        int[] massiv2 = { 1, 2, 3 };
//        NaitiRavnovesie(massiv1);
//        NaitiRavnovesie(massiv2);
//    }
//    static void NaitiRavnovesie(int[] massiv)
//    {
//        int dlina = massiv.Length;
//        int summaPravo = 0;
//        foreach (int x in massiv) summaPravo += x;
//        int summaLevo = 0;
//        int indeks = -1;
//        for (int i = 0; i < dlina; i++)
//        {
//            summaPravo -= massiv[i];
//            if (summaLevo == summaPravo) { indeks = i; break; }
//            summaLevo += massiv[i];
//        }
//        Console.WriteLine("результат: " + indeks);
//    }
//}