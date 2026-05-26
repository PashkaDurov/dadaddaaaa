//using System;
//class Product
//{
//    private double _basePrice;
//    public double Discount { get; set; }
//    public double FinalPrice
//    {
//        get { return _basePrice * (1 - Discount / 100.0); }
//        set { _basePrice = value / (1 - Discount / 100.0); }
//    }
//    public Product(double basePrice, double discount) { _basePrice = basePrice; Discount = discount; }
//}
//class Program
//{
//    static void Main()
//    {
//        Product p = new Product(1000, 20);
//        Console.WriteLine(p.FinalPrice);
//        p.FinalPrice = 1600;
//        Console.WriteLine(p.FinalPrice);
//    }
//}