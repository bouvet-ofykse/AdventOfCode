namespace AdventOfCode2026._04;

public class December4_PartTwo
{
    public static long CalculateNumberOfInstructions()
    {
        string barcode = string.Concat(File.ReadLines("../../../04/PuzzleInput.txt"));
        
        Console.WriteLine(barcode);

        return December4_PartOne.FindMinimum(barcode);
    }

}