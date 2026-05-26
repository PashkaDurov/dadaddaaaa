//using System;
//class TimeInterval
//{
//    public int Chasy { get; set; }
//    public int Minuty { get; set; }
//    public int Sekundy { get; set; }
//    public TimeInterval(int obshchieSekundy)
//    {
//        Chasy = obshchieSekundy / 3600;
//        int ostatok = obshchieSekundy % 3600;
//        Minuty = ostatok / 60;
//        Sekundy = ostatok % 60;
//    }
//    public void Vivesti()
//    {
//        Console.WriteLine(Chasy.ToString("D2") + ":" + Minuty.ToString("D2") + ":" + Sekundy.ToString("D2"));
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        TimeInterval t = new TimeInterval(9105);
//        t.Vivesti();
//    }
//}