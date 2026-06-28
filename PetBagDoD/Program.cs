using System;
using PetBagDoD;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Enter pet type (0 = Dog, 1 = Cat");
        byte type = byte.Parse(Console.ReadLine());
        
        Console.WriteLine("Enter pet name");
        string name = Console.ReadLine();
        
        Console.WriteLine("Enter pet age");
        int age = int.Parse(Console.ReadLine());
        
        CheckInSystem.CheckIn(type, name, age);
        
        Console.WriteLine("Pet checkin successful!");
    }
}