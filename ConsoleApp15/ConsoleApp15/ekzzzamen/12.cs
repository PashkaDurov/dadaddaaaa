//using System;
//using System.Collections.Generic;
//class TextAnalyzer
//{
//    private string _tekst;
//    public TextAnalyzer(string tekst) { _tekst = tekst; }
//    public List<KeyValuePair<string, int>> GetWordFrequency()
//    {
//        var slovar = new Dictionary<string, int>();
//        RazbitRekursivno(_tekst, 0, "", slovar);
//        return new List<KeyValuePair<string, int>>(slovar);
//    }
//    private void RazbitRekursivno(string tekst, int indeks, string tekusheeSlovo, Dictionary<string, int> slovar)
//    {
//        if (indeks >= tekst.Length) { if (tekusheeSlovo.Length > 0) DobavitVSlovar(tekusheeSlovo, slovar); return; }
//        char simvol = tekst[indeks];
//        if (char.IsLetterOrDigit(simvol)) RazbitRekursivno(tekst, indeks + 1, tekusheeSlovo + simvol, slovar);
//        else { if (tekusheeSlovo.Length > 0) DobavitVSlovar(tekusheeSlovo, slovar); RazbitRekursivno(tekst, indeks + 1, "", slovar); }
//    }
//    private void DobavitVSlovar(string slovo, Dictionary<string, int> slovar)
//    {
//        string nizhnee = slovo.ToLower();
//        if (slovar.ContainsKey(nizhnee)) slovar[nizhnee]++; else slovar[nizhnee] = 1;
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        TextAnalyzer analyzer = new TextAnalyzer("привет мир привет код");
//        var res = analyzer.GetWordFrequency();
//        foreach (var p in res) Console.WriteLine(p.Key + ": " + p.Value);
//    }
//}