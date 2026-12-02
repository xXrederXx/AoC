using AoC.Common;

namespace AoC.Y2026.Day01;

internal static class Program
{
    public static void Main(string[] args)
    {
        System.Console.WriteLine("Advent of Code 2026 - Day 01");

        string[] input = FileHelper.GetLines("data/input.txt");
        
        SolutionVerifier.VerifyAndLog("Part 1:", "64195560", Part1(input));
        SolutionVerifier.VerifyAndLog("Part 2:", "294123312", Part2(input));
    }

    static string Part1(string[] input)
    {
        Dictionary<int, int> idApearances = new();
        foreach(string line in input)
        {
            int idAsInt = int.Parse(line);
            int current = idApearances.GetValueOrDefault(idAsInt, 0);
            idApearances[idAsInt] = current + 1;
        }
        var sortedIds = idApearances.OrderByDescending(kvp => kvp.Value);
        var result = sortedIds.Take(3).Select(kvp => kvp.Key).Aggregate((a, b) => a * b);
        return result.ToString(); 
    }

    static string Part2(string[] input)
    {
        Dictionary<int, int> idApearances = new();
        foreach(string line in input)
        {
            int idAsInt = int.Parse(line);
            int current = idApearances.GetValueOrDefault(idAsInt, 0);
            idApearances[idAsInt] = current + 1;
        }
        var sortedIds = idApearances.OrderBy(kvp => kvp.Value);
        var result = sortedIds.Take(3).Select(kvp => kvp.Key).Aggregate((a, b) => a * b);
        return result.ToString(); 
    }
}

