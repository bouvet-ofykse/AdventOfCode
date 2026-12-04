namespace AdventOfCode2026._04;

public class December4_PartOne
{
    public static long CalculateNumberOfInstructions()
    {
        IEnumerable<string> barcodes = File.ReadLines("../../../04/PuzzleInput.txt");

        int total = 0;

        foreach (string barcode in barcodes)
        {
            int minimum = FindMinimum(barcode);

            total += minimum;

            Console.WriteLine($"{barcode}: {minimum}");
        }

        return total;
    }
    

    public static int FindMinimum(string barcode)
    {
        for (int i = 1; i <= barcode.Length; i++)
        {
            char[] instructions = new char[i];

            bool valid = true;

            for (int j = 0; j < barcode.Length; j++)
            {
                int instructionIndex = j % i;

                if (barcode[j] == '?')
                    continue;

                if (instructions[instructionIndex] == '\0')
                {
                    instructions[instructionIndex] = barcode[j];
                }
                else if (instructions[instructionIndex] != barcode[j])
                {
                    valid = false;
                    break;
                }
            }

            if (valid)
                return i;
        }
        return barcode.Length;
    }
}



