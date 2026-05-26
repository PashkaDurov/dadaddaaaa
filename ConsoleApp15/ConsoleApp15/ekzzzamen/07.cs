//using System;
//class Program
//{
//    static void Main()
//    {
//        int[,] matrica = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
//        int razmer = matrica.GetLength(0);
//        for (int i = 0; i < razmer; i++)
//        {
//            for (int j = i + 1; j < razmer; j++)
//            {
//                int vremya = matrica[i, j];
//                matrica[i, j] = matrica[j, i];
//                matrica[j, i] = vremya;
//            }
//        }
//        for (int i = 0; i < razmer; i++)
//        {
//            for (int j = 0; j < razmer; j++) Console.Write(matrica[i, j] + " ");
//            Console.WriteLine();
//        }
//    }
//}