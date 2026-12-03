namespace AdventOfCode2026._03;

public class December3_PartOne
{
    public static long CalculateNumberOfSquares()
    {
        IEnumerable<string> rows = File.ReadLines("../../../03/PuzzleInput.txt");
        
        var mapHeight = rows.Count();
        var mapWidth = rows.First().Length;
        
        var numberOfSquares = 0;
        
        
        for (int i = 0; i < rows.Count(); i++)
        {
            for (int j = 0; j < mapWidth; j++)
            {
                if (rows.ElementAt(i)[j] == '#' )
                {
                    Console.WriteLine($"Fant et hjørne i ({i}, {j})");

                        for (int sideLenght = 1; sideLenght < Math.Max(mapHeight, mapWidth) +1; sideLenght++)
                        {
                            if (i + sideLenght < mapHeight && j + sideLenght < mapWidth)
                            {
                                if (rows.ElementAt(i + sideLenght)[j] == '#' &&
                                    rows.ElementAt(i)[j + sideLenght] == '#' &&
                                    rows.ElementAt(i + sideLenght)[j + sideLenght] == '#')
                                {
                                    Console.WriteLine($"Fant firkant med øverste venstre hjørne i ({i}, {j})");
                                    numberOfSquares++;

                                }
                            }
                        }
                }
            }
        }
        
        return numberOfSquares;
    }
}