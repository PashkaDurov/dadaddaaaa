//using System;
//using System.Collections.Generic;
//using System.Linq;
//class Student
//{
//    public string Name { get; set; }
//    public int Grade { get; set; }
//}
//class Program
//{
//    static void Main()
//    {
//        List<Student> students = new List<Student> {
//            new Student { Name = "иван", Grade = 85 }, new Student { Name = "", Grade = 90 },
//            new Student { Name = "алексей", Grade = 75 }, new Student { Name = null, Grade = 60 },
//            new Student { Name = "алексей", Grade = 85 }
//        };
//        var result = students.Where(s => s.Name != null && s.Name != "" && s.Grade > 70).OrderByDescending(s => s.Grade).ThenBy(s => s.Name).ToList();
//        foreach (var s in result) Console.WriteLine(s.Name + " " + s.Grade);
//    }
//}