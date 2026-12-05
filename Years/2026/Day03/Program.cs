using AoC.Common;

namespace AoC.Y2026.Day03;

internal static class Program
{
    public static void Main(string[] args)
    {
        System.Console.WriteLine("Advent of Code 2026 - Day 03");

        string[] input = FileHelper.GetLines("data/input.txt");

        SolutionVerifier.VerifyAndLog("Part 1:", "270", Part1(input));
        SolutionVerifier.VerifyAndLog("Part 2:", "821", Part2(input));
    }

    static string Part1(string[] input)
    {
        Grid<bool> grid = new Grid<bool>(input, (ch) => ch == '#');

        int maxSize = Math.Min(grid.Width, grid.Height);
        int numSquares = 0;

        for (int size = 1; size < maxSize; size++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                for (int y = 0; y < grid.Height; y++)
                {
                    if (!IsSquareInBounds(grid, x, y, size))
                    {
                        continue;
                    }
                    // Check the value at the anchor
                    if (!grid.GetValue(x, y))
                    {
                        continue;
                    }

                    // Check the top right value
                    if (!grid.GetValue(x + size, y))
                    {
                        continue;
                    }

                    // Check the bottom left value
                    if (!grid.GetValue(x, y + size))
                    {
                        continue;
                    }

                    // Check the bottom right value
                    if (!grid.GetValue(x + size, y + size))
                    {
                        continue;
                    }

                    //MATCH
                    numSquares++;
                }
            }
        }

        return numSquares.ToString();
    }

    private static bool IsRotatedSquareInBounds(
        Grid<bool> grid,
        Vector2Int a,
        Vector2Int b,
        Vector2Int c,
        Vector2Int d
    )
    {
        var tmp = new Vector2Int[] { a, b, c, d };
        foreach (Vector2Int vec in tmp)
        {
            if (vec.X < 0 || vec.X >= grid.Width)
            {
                return false;
            }
            if (vec.Y < 0 || vec.Y >= grid.Height)
            {
                return false;
            }
        }
        return true;
    }

    private static bool IsSquareInBounds(Grid<bool> grid, int x, int y, int size)
    {
        if (x + size >= grid.Width)
        {
            return false;
        }
        if (y + size >= grid.Height)
        {
            return false;
        }
        return true;
    }

    static string Part2(string[] input)
    {
        Grid<bool> grid = new Grid<bool>(input, (ch) => ch == '#');

        int maxSize = Math.Min(grid.Width, grid.Height);
        int numSquares = 0;

        for (int size = 1; size < maxSize; size++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                for (int y = 0; y < grid.Height; y++)
                {
                    for (int rot = 0; rot < size; rot++)
                    {
                        int xOffset = size - rot;
                        int yOffset = rot;

                        Vector2Int anchor = new Vector2Int(x, y);
                        Vector2Int first = new Vector2Int(anchor.X + xOffset, anchor.Y + yOffset);
                        Vector2Int second = new Vector2Int(first.X - yOffset, first.Y + xOffset);
                        Vector2Int third = new Vector2Int(second.X - xOffset, second.Y - yOffset);
                        if (!IsRotatedSquareInBounds(grid, anchor, first, second, third))
                        {
                            continue;
                        }
                        if (!grid.GetValue(anchor))
                        {
                            continue;
                        }
                        if (!grid.GetValue(first))
                        {
                            continue;
                        }
                        if (!grid.GetValue(second))
                        {
                            continue;
                        }
                        if (!grid.GetValue(third))
                        {
                            continue;
                        }

                        //MATCH
                        numSquares++;
                    }
                }
            }
        }

        return numSquares.ToString();
    }
}
