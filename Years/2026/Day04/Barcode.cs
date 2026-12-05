namespace AoC.Y2026.Day04;

public class Barcode
{
    private readonly string Sequence;
    public Barcode(string sequence)
    {
        Sequence = sequence;
    }

    public string[] SplitIntoLength(int len)
    {
        var requiredLength = Math.Ceiling((double)Sequence.Length / len) * len;
        var ajustedSequence = Sequence.PadRight((int)requiredLength).Replace(' ', '?');
        List<string> parts = [];
        for(int i = 0; i < ajustedSequence.Length; i += len)
        {
            parts.Add(ajustedSequence.Substring(i, len));
        }
        return parts.ToArray();
    }
}