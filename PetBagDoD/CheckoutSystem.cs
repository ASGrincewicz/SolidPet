namespace PetBagDoD;

public class CheckoutSystem
{
    public static void Checkout(int id)
    {
        if (!PetData.IsCheckedIn[id])
        {
            Console.WriteLine("Pet is already checked out.");
            return;
        }
        
        PetData.CheckOutTime[id] = DateTime.Now;
        PetData.IsCheckedIn[id] = false;
        
        Console.WriteLine($"{PetData.PetName[id]} checked out at {PetData.CheckOutTime[id]}");
    }
}