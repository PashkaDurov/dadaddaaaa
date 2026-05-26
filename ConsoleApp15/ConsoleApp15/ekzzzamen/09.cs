//using System;
//using System.Collections.Generic;
//class Program
//{
//    static void Main()
//    {
//        double[] a1 = { 1.5, 2.5 };
//        double[] a2 = { 3.0, 4.0 };
//        var res1 = Obedinat(a1, a2);
//        foreach (double d in res1) Console.Write(d + " ");
//        Console.WriteLine();
//        List<int> l1 = new List<int> { 1, 2, 3, 4 };
//        List<int> l2 = new List<int> { 5, 6, 7, 8 };
//        var res2 = Obedinat(l1, l2);
//        foreach (int x in res2) Console.Write(x + " ");
//        Console.WriteLine();
//        Console.WriteLine(Obedinat("привет", "мир"));
//    }
//    static double[] Obedinat(double[] a, double[] b)
//    {
//        double[] res = new double[a.Length + b.Length];
//        a.CopyTo(res, 0);
//        b.CopyTo(res, a.Length);
//        return res;
//    }
//    static List<int> Obedinat(List<int> l1, List<int> l2)
//    {
//        List<int> res = new List<int>();
//        foreach (int x in l1) if (x % 2 == 0) res.Add(x);
//        foreach (int x in l2) if (x % 2 == 0) res.Add(x);
//        return res;
//    }
//    static string Obedinat(string s1, string s2)
//    {
//        return s1 + "-" + s2;
//    }
//}