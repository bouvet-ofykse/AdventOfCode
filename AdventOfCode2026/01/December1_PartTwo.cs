namespace AdventOfCode2026._01;

public class December1_PartTwo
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

        ids = ids.OrderBy(id => id.Value).ToDictionary(pair => pair.Key, pair => pair.Value);
        var leastCommonIds = ids.Take(3).Select(id => long.Parse(id.Key)).ToList();

        return leastCommonIds[0] * leastCommonIds[1] * leastCommonIds[2];
    }
}