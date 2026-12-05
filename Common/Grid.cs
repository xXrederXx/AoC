namespace AoC.Common;

public sealed class Grid<T>
{
    private T[,] Data { get; }
    public int Width { get; private init; }
    public int Height { get; private init; }

    public Grid(string[] fileContent, Func<char, T> selector)
    {
        Width = fileContent.Max(line => line.Length);
        Height = fileContent.Length;
        Data = new T[Width, Height];

        for (int lineIdx = 0; lineIdx < fileContent.Length; lineIdx++)
        {
            string line = fileContent[lineIdx];
            for (int chIdx = 0; chIdx < line.Length; chIdx++)
            {
                char ch = line[chIdx];
                Data[chIdx, lineIdx] = selector(ch);
            }
        }
    }

    public T GetValue(int x, int y) => Data[x, y];
    public T GetValue(Vector2Int vec) => Data[vec.X, vec.Y];

    public override string ToString()
    {
        return $"Grid<{typeof(T)}>[{Width},{Height}]";
    }
}
