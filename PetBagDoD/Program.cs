using System;
using PetBagDoD;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Pet System");
        Console.WriteLine("----------");
        Console.WriteLine("1. Check In a Pet");
        Console.WriteLine("2. Check Out a Pet");
        Console.WriteLine("0. Exit");
        Console.WriteLine();
        Console.Write("Select an option: ");

        string input = Console.ReadLine();

        switch (input)
        {
            case "1":
                RunCheckIn();
                break;

            case "2":
                RunCheckOut();
                break;

            case "0":
                Console.WriteLine("Goodbye.");
                return;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }

    private static void RunCheckIn()
    {
        Console.WriteLine("Enter pet type (0 = Dog, 1 = Cat):");
        byte type = byte.Parse(Console.ReadLine());

        Console.WriteLine("Enter pet name:");
        string name = Console.ReadLine();

        Console.WriteLine("Enter pet age:");
        int age = int.Parse(Console.ReadLine());

        CheckInSystem.CheckIn(type, name, age);

        Console.WriteLine("Pet checked in successfully.");
    }

    private static void RunCheckOut()
    {
        Console.WriteLine("Enter pet ID to check out:");
        int id = int.Parse(Console.ReadLine());

        CheckoutSystem.Checkout(id);
    }
}