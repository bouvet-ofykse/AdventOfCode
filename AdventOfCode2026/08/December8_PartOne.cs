namespace AdventOfCode2026._08;

public class December8_PartOne
{
    public static string SolvePassword()
    {
        string[] instructions = File.ReadAllLines("../../../08/PuzzleInput.txt");

        var seed = instructions[0].Split(" ").Last();
        var passwordStart = int.Parse(instructions[1].Split(" ").Last());
        var passwordLength = int.Parse(instructions[2].Split(" ").Last());
        
        var currentString = seed;

        var N = 1;
        while (currentString.Length < passwordLength + passwordStart)
        {
            currentString += new string(currentString.Substring(N-1, N).Reverse().ToArray());
            N++;
        }

        return currentString.Substring(passwordStart -1, passwordLength);
    }
    
}