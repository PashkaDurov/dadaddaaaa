//using System;
//class Employee
//{
//    public string Name { get; set; }
//    public double BaseSalary { get; set; }
//    public virtual double CalculateBonus() { return BaseSalary * 0.1; }
//}
//class Manager : Employee
//{
//    public int SubordinatesCount { get; set; }
//    public override double CalculateBonus() { return BaseSalary * (0.1 + SubordinatesCount * 0.02); }
//}
//class Department
//{
//    public Employee[] Employees { get; set; }
//    public double CalculateTotalBonus()
//    {
//        double sum = 0;
//        foreach (var e in Employees) sum += e.CalculateBonus();
//        return sum;
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Employee e1 = new Employee { BaseSalary = 1000 };
//        Manager m1 = new Manager { BaseSalary = 2000, SubordinatesCount = 3 };
//        Department d = new Department { Employees = new Employee[] { e1, m1 } };
//        Console.WriteLine(d.CalculateTotalBonus());
//    }
//}