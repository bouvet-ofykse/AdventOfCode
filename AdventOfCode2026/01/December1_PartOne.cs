namespace AdventOfCode2026._01;

public class December1_PartOne
{
    public static long Calculate()
    {
        IEnumerable<string> lines = File.ReadLines("../../../01/PuzzleInput.txt");

        Dictionary<string, long> ids = new Dictionary<string, long>();

        foreach (var line in lines)
        {
            if (ids.ContainsKey(line))
            {
                ids[line]++;
            }
            else
            {
                ids[line] = 1;
            }
        }

        ids = ids.OrderByDescending(id => id.Value).ToDictionary(pair => pair.Key, pair => pair.Value);
        var mostCommonIds = ids.Take(3).Select(id => long.Parse(id.Key)).ToList();

        return mostCommonIds[0] * mostCommonIds[1] * mostCommonIds[2];
    }
}