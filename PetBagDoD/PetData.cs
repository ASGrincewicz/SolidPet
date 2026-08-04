using System.Diagnostics.CodeAnalysis;

namespace PetBagDoD;

[SuppressMessage("ReSharper", "CollectionNeverQueried.Global")]
public static class PetData
{
    private const int MaxPets = 100;
    
    //Structure of Arrays (SoA)
    public static byte[]  PetType = new byte[MaxPets]; // 0 = Dog, 1 = Cat, 2
    public static          string[] PetName = new string[MaxPets];
    public static          int[]    PetAge  = new int[MaxPets];
    
    //timestamps
    public static DateTime[] CheckInTime = new DateTime[MaxPets];
    public static DateTime[] CheckOutTime = new DateTime[MaxPets];
    
    public static byte[] IsCheckedIn = new byte[MaxPets];
    
    
    public static int PetCount = 0;
}