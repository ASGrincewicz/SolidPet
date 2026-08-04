namespace PetBagDoD;

public static class CheckInSystem
{
    public static void CheckIn(PetType type, string name, int age)
    {
        int id = PetData.PetCount;
        
        PetData.PetType[id] = (byte)type;
        PetData.PetName[id] = name;
        PetData.PetAge[id] = age;
        
        PetData.CheckInTime[id] = DateTime.Now;
        PetData.IsCheckedIn[id] = (byte)CheckInStatus.In;
        
        PetData.PetCount++;
    }
}