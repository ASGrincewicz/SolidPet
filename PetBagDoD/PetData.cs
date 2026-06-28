namespace PetBagDoD;

public static class PetData
{
    public const int MaxPets = 100;
    
    //Structure of Arrays (SoA)
    public static byte[] PetType = new byte[MaxPets]; // 0 = Dog, 1 = Cat, 2
    public static string[] PetName = new string[MaxPets];
    public static int[] PetAge = new int[MaxPets];
    
    //timestamps
    public static DateTime[] CheckInTime = new DateTime[MaxPets];
    public static DateTime[] CheckOutTime = new DateTime[MaxPets];
    
    public static bool[] IsCheckedIn = new bool[MaxPets];
    
    
    public static int PetCount = 0;
}