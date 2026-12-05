using AoC.Common;

namespace AoC.Y2026.Day04;

internal static class Program
{
    public static void Main(string[] args)
    {
        System.Console.WriteLine("Advent of Code 2026 - Day 04");

        string[] input = FileHelper.GetLines("data/input.txt");

        SolutionVerifier.VerifyAndLog("Part 1:", "7973", Part1(input));
        SolutionVerifier.VerifyAndLog("Part 2:", "1919", Part2(input));
    }

    static string Part1(string[] input)
    {
        var barcodes = input.Select(line => new Barcode(line));
        int total = 0;
        foreach (var barcode in barcodes)
        {
            total += BarcodeInstructionLen(barcode);
        }
        return total.ToString();
    }

    private static int BarcodeInstructionLen(Barcode barcode)
    {
        int currentLen = 0;
        while (true)
        {
            currentLen++;
            var splits = barcode.SplitIntoLength(currentLen);
            if (SplitsCombinWork(splits))
            {
                return currentLen;
            }
        }
    }

    static bool SplitsCombinWork(string[] splits)
    {
        char[] combined = new string('?', splits[0].Length).ToCharArray();
        foreach (var split in splits)
        {
            for (int i = 0; i < split.Length; i++)
            {
                char combinedChar = combined[i];
                char splitChar = split[i];

                char newChar;
                if (combinedChar == '?')
                {
                    newChar = splitChar;
                }
                else if (splitChar == '?')
                {
                    newChar = combinedChar;
                }
                // Neither is a ?, so they must equal or they conflict
                else if (combinedChar == splitChar)
                {
                    newChar = combinedChar;
                }
                else
                {
                    return false;
                }
                combined[i] = newChar;
            }
        }
        return true;
    }

    static string Part2(string[] input)
    {
        string sequence = string.Join("", input);
        return BarcodeInstructionLen(new Barcode(sequence)).ToString();
    }
}
