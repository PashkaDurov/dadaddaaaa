//using System;
//using System.Collections.Generic;
//abstract class GeometricShape
//{
//    public abstract double GetArea();
//    public virtual void PrintInfo() { Console.WriteLine("фигура"); }
//}
//class Circle : GeometricShape
//{
//    public double Radius { get; set; }
//    public override double GetArea() { return Math.PI * Radius * Radius; }
//    public override void PrintInfo() { Console.WriteLine("круг, радиус: " + Radius); }
//}
//class Rectangle : GeometricShape
//{
//    public double Width { get; set; }
//    public double Height { get; set; }
//    public override double GetArea() { return Width * Height; }
//    public override void PrintInfo() { Console.WriteLine("прямоугольник, стороны: " + Width + " " + Height); }
//}
//class Program
//{
//    static void Main()
//    {
//        List<GeometricShape> figures = new List<GeometricShape> { new Circle { Radius = 5 }, new Rectangle { Width = 4, Height = 6 } };
//        foreach (var f in figures) { f.PrintInfo(); Console.WriteLine("площадь: " + f.GetArea()); }
//    }
//}