namespace AdventOfCode2026._02;

public class December2_PartTwo
{

    public static long CalculateRearrangedTravelDistance()
    {
        var instructions = File.ReadAllText("../../../02/PuzzleInput.txt").ToList();

        var pattern = new List<char> { 'r', 'o', 'y', 'g', 'b', 'v' };

        var remaining = instructions
            .GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Count());

        int currentPosition = 0;
        long distance = 0;

        while (remaining.Values.Any(count => count > 0))
        {
            var furthestIntruction = pattern
                .Select((color, index) => new
                {
                    Color = color,
                    Distance = (index - currentPosition + 6) % 6 == 0
                        ? 6
                        : (index - currentPosition + 6) % 6
                })
                .OrderByDescending(x => x.Distance)
                .First(x => remaining.ContainsKey(x.Color) &&
                            remaining[x.Color] > 0);

            distance += furthestIntruction.Distance;

            currentPosition = pattern.IndexOf(furthestIntruction.Color);

            remaining[furthestIntruction.Color]--;
        }

        return distance;
    }

}