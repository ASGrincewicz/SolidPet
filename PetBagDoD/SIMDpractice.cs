using System.Numerics;

namespace PetBagDoD;

public static class SIMDpractice
{
    private static byte[] data = { 1, 0, 1, 0, 1, 0, 0, 0, 1, 1, 1, 1,0,1,1,1 };
    private static byte targetValue = 1;
    
    public static void PracticeSIMD()
    {
        Vector<byte> targetVector = new Vector<byte>(targetValue);
        int SIMDwidth = Vector<byte>.Count;
        
        Vector<byte> block = new Vector<byte>(data,0);
        Vector<byte> mask = Vector.Equals(block,targetVector);
        
        Console.WriteLine("Block:");
        for(int lane = 0; lane < SIMDwidth; lane++)
        {
            Console.Write(block[lane] + " ");
        }

        Console.WriteLine();
        Console.WriteLine("\nMask:");
        for(int lane = 0; lane < SIMDwidth; lane++)
        {
            Console.Write(mask[lane] + " ");
        }
        
        Console.WriteLine();
        
        Console.WriteLine("\nMatching Lanes:");
        for(int lane = 0; lane < SIMDwidth; lane++)
        {
            if(mask[lane] != 0)
            {
                Console.Write($"\nLane {lane} matched");
            }
        }
    }
}