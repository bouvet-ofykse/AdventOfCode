namespace AdventOfCode2026._02;

public class December2_PartOne
{
    public static long CalculateTravelDistance()
    {
        var waypoints = File.ReadAllText("../../../02/PuzzleInput.txt").ToList();

        long distance = 0;
        
        List<char> waypointPattern = new List<char>(new [] { 'o', 'y', 'g', 'b', 'v', 'r' });
        
        foreach (var waypoint in waypoints)
        {
            distance +=waypointPattern.IndexOf(waypoint) + 1;
            waypointPattern = waypointPattern.Skip(waypointPattern.IndexOf(waypoint)+1).Concat(waypointPattern.Take(waypointPattern.IndexOf(waypoint)+1)).ToList();
        }

        return distance;
    }
}