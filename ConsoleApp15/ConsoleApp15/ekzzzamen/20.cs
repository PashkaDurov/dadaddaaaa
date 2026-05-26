//using System;
//using System.IO;
//using System.Collections.Generic;
//class GameCharacter
//{
//    public string Name { get; set; }
//    public int Level { get; set; }
//    public bool IsCrit { get; set; }
//}
//class Program
//{
//    static void Main()
//    {
//        GameCharacter[] heroes = { new GameCharacter { Name = "герой1", Level = 10, IsCrit = true }, new GameCharacter { Name = "герой2", Level = 20, IsCrit = false } };
//        Zapisat(heroes);
//        Schitat();
//    }
//    static void Zapisat(GameCharacter[] massiv)
//    {
//        using (BinaryWriter w = new BinaryWriter(File.Open("heroes.dat", FileMode.Create)))
//        {
//            w.Write(massiv.Length);
//            foreach (var h in massiv) { w.Write(h.Name); w.Write(h.Level); w.Write(h.IsCrit); }
//        }
//    }
//    static void Schitat()
//    {
//        using (BinaryReader r = new BinaryReader(File.Open("heroes.dat", FileMode.Open)))
//        {
//            int count = r.ReadInt32();
//            List<GameCharacter> result = new List<GameCharacter>();
//            for (int i = 0; i < count; i++) result.Add(new GameCharacter { Name = r.ReadString(), Level = r.ReadInt32(), IsCrit = r.ReadBoolean() });
//            foreach (var h in result) Console.WriteLine(h.Name + " " + h.Level + " " + h.IsCrit);
//        }
//    }
//}