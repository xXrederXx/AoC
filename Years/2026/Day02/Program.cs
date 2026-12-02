using AoC.Common;

namespace AoC.Y2026.Day02;

internal static class Program
{
    public static void Main(string[] args)
    {
        System.Console.WriteLine("Advent of Code 2026 - Day 02");

        string[] input = FileHelper.GetLines("data/input.txt");

        SolutionVerifier.VerifyAndLog("Part 1:", "3697", Part1(input));
        SolutionVerifier.VerifyAndLog("Part 2:", "6109", Part2(input));
    }

    static string Part1(string[] input)
    {
        string sequence = input[0];
        var distances = generateDistancePairs();

        char current = 'r';
        int distance = 0;
        foreach (char next in sequence)
        {
            distance += distances[new Tuple<char, char>(current, next)];
            current = next;
        }

        return distance.ToString();
    }

    static string Part2(string[] input)
    {
        string sequence = input[0];
        var distances = generateDistancePairs();
        Dictionary<char, uint> numWaypoints = new();

        foreach (char c in sequence)
        {
            numWaypoints[c] = numWaypoints.GetValueOrDefault(c, 0U) + 1U;
        }

        char current = 'r';
        uint distance = 0;
        while (numWaypoints.Count != 0)
        {
            var best = distances
                .Where(x => x.Key.Item1 == current)
                .Where(x => numWaypoints.ContainsKey(x.Key.Item2))
                .MaxBy(x => x.Value);
            distance += (uint)best.Value;
            uint leftOfBest = numWaypoints[best.Key.Item2];
            distance += (leftOfBest - 1) * 6;
            numWaypoints.Remove(best.Key.Item2);
            current = best.Key.Item2;
        }

        return distance.ToString();
    }

    static Dictionary<Tuple<char, char>, int> generateDistancePairs()
    {
        string instructions = "roygbv";
        int numInstructions = instructions.Length;
        instructions = instructions + instructions;
        Dictionary<Tuple<char, char>, int> pairs = new();

        for (int i = 0; i < numInstructions; i++)
        {
            for (int j = 0; j < numInstructions; j++)
            {
                char startChar = instructions[i];
                char endChar = instructions[j];

                string toSearch = instructions.Substring(i + 1);
                int distance = toSearch.IndexOf(endChar) + 1;
                pairs.Add(new Tuple<char, char>(startChar, endChar), distance);
            }
        }

        return pairs;
    }
}
