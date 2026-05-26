//using System;
//using System.Collections.Generic;
//class Program
//{
//    static void Main()
//    {
//        int[] vesa = { 200, 300, 400, 500, 600 };
//        int cel = 900;
//        var result = NaitiKombinacii(vesa, cel);
//        foreach (var k in result) Console.WriteLine(string.Join(", ", k));
//    }
//    static List<List<int>> NaitiKombinacii(int[] vesa, int cel)
//    {
//        List<List<int>> result = new List<List<int>>();
//        Rekursiya(vesa, cel, 0, new List<int>(), result);
//        return result;
//    }
//    static void Rekursiya(int[] vesa, int ostalos, int indeks, List<int> tekushchaya, List<List<int>> result)
//    {
//        if (ostalos == 0) { result.Add(new List<int>(tekushchaya)); return; }
//        for (int i = indeks; i < vesa.Length; i++)
//        {
//            if (vesa[i] <= ostalos)
//            {
//                tekushchaya.Add(vesa[i]);
//                Rekursiya(vesa, ostalos - vesa[i], i + 1, tekushchaya, result);
//                tekushchaya.RemoveAt(tekushchaya.Count - 1);
//            }
//        }
//    }
//}