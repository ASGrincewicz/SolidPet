namespace PetBagDoD;

public static class CheckoutSystem
{
    public static void Checkout(int id)
    {
        if (PetData.IsCheckedIn[id] == (int)CheckInStatus.In)
        {
            Console.WriteLine("Pet is already checked out.");
            return;
        }
        
        PetData.CheckOutTime[id] = DateTime.Now;
        PetData.IsCheckedIn[id] = (byte)CheckInStatus.Out;
        
        Console.WriteLine($"{PetData.PetName[id]} checked out at {PetData.CheckOutTime[id]}");
    }
}