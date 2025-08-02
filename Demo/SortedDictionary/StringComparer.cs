namespace Demo.SortedDictionary;

internal class StringComparer :  IComparer<string>
{
    public int Compare(string? x, string? y)
    {
        return String.Compare(x, y);
    }
}