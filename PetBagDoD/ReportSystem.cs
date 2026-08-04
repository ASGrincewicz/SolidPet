namespace PetBagDoD;

public static class ReportSystem
{
    public static void ListPetsCheckedIn()
    {
        Dictionary<string,PetType> CheckedInPets = [];
        for (int i = 0; i < PetData.PetCount; i++)
        {
            if(PetData.IsCheckedIn[i] == (byte)CheckInStatus.In)
                CheckedInPets.Add(PetData.PetName[i],(PetType)PetData.PetType[i]);
        }
        foreach(KeyValuePair<string,PetType> pet in CheckedInPets)
        {
            Console.WriteLine($"{pet.Key}, {pet.Value}");
        }
    }
}