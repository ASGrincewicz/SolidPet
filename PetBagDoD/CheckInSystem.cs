namespace PetBagDoD;

public class CheckInSystem
{
    public static void CheckIn(byte type, string name, int age)
    {
        int id = PetData.PetCount;
        
        PetData.PetType[id] = type;
        PetData.PetName[id] = name;
        PetData.PetAge[id] = age;
        
        PetData.CheckInTime[id] = DateTime.Now;
        PetData.IsCheckedIn[id] = true;
        
        PetData.PetCount++;
    }
}