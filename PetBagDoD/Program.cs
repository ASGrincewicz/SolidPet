using PetBagDoD;

public static class Program
{
    public static void Main()
    {
        ShowMenu();
        string? input = Console.ReadLine();

        while(input != "0")
        {
            switch (input)
            {
                case "1":
                    RunCheckIn();
                    break;

                case "2":
                    RunCheckOut();
                    break;
                case "3":
                    ReportSystem.ListPetsCheckedIn();
                    break;
                case "4":
                    ShowMenu();
                    break;
                case "5":
                    SIMDpractice.PracticeSIMD();
                    break;
                
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
            input = Console.ReadLine();
        }
        Console.WriteLine("Goodbye.");
    }

    private static void ShowMenu()
    {
        Console.WriteLine("Pet System");
        Console.WriteLine("----------");
        Console.WriteLine("1. Check In a Pet");
        Console.WriteLine("2. Check Out a Pet");
        Console.WriteLine("3. List Pets Checked In");
        Console.WriteLine("4. Show Menu");
        Console.WriteLine("0. Exit");
        Console.WriteLine();
        Console.Write("Select an option: ");
    }

    private static void RunCheckIn()
    {
        ListPetTypes();
        Console.WriteLine("Enter pet type:");
        byte type = byte.Parse(Console.ReadLine() ?? "");

        Console.WriteLine("Enter pet name:");
        string? name = Console.ReadLine();

        Console.WriteLine("Enter pet age:");
        int age = int.Parse(Console.ReadLine() ?? "");

        if (name != null) CheckInSystem.CheckIn((PetType)type, name, age);

        Console.WriteLine("Pet checked in successfully.");
    }

    private static void RunCheckOut()
    {
        Console.WriteLine("Enter pet ID to check out:");
        int id = int.Parse(Console.ReadLine() ?? "");

        CheckoutSystem.Checkout(id);
    }

    private static void ListPetTypes()
    {
        for(int i =0; i < Enum.GetNames<PetType>().Length; i++)
        {
            Console.WriteLine($"{i} = {Enum.GetName(typeof(PetType), i)}");
        }
    }
}