namespace AdventOfCode2026._03;

public class December3_PartTwo
{
    public static long CalculateNumberOfRotatedSquares()
    {
        IEnumerable<string> rows = File.ReadLines("../../../03/PuzzleInput.txt");
        
        var mapHeight = rows.Count();
        var mapWidth = rows.First().Length;
        
        List<(int y, int x)> coordinates = new List<(int y, int x)>();
        
        var numberOfSquares = 0;
        
        for (int i = 0; i < rows.Count(); i++)
        {
            for (int j = 0; j < mapWidth; j++)
            {
                if (rows.ElementAt(i)[j] == '#' )
                {
                    coordinates.Add((i, j));
                }
            }
        }
        
        foreach (var corner1 in coordinates)
        {
            foreach (var corner2 in coordinates)
            {
                if (corner2.y < corner1.y || corner2.x <= corner1.x)
                    continue;

                var xDistance = corner2.y - corner1.y;  
                var yDistance = corner2.x - corner1.x;       

                (int y, int x) corner3 = (corner1.y + yDistance, corner1.x - xDistance);
                (int y, int x) corner4 = (corner2.y + yDistance, corner2.x - xDistance);

                if (corner3.y >= 0 && corner3.y < mapHeight &&
                    corner3.x >= 0 && corner3.x < mapWidth &&
                    corner4.y >= 0 && corner4.y < mapHeight &&
                    corner4.x >= 0 && corner4.x < mapWidth &&
                    coordinates.Contains(corner3) &&
                    coordinates.Contains(corner4))
                {
                    Console.WriteLine($"Fant rotert firkant med koordinater: ({corner1.y}, {corner1.x}), ({corner2.y}, {corner2.x}), ({corner3.y}, {corner3.x}), ({corner4.y}, {corner4.x})");
                    numberOfSquares++;
                }
            }
        }
        
        return numberOfSquares;
    }
}