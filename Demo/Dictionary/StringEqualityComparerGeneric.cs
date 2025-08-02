namespace Demo.Dictionary;

internal class StringEqualityComparerGeneric : EqualityComparer<string>
{
    public override bool Equals(string? x, string? y)
    {
        return x?.ToLower().Equals(y.ToLower()) ?? false;
    }

    public override int GetHashCode(string obj)
    {
        return obj?.GetHashCode() ?? throw new Exception("obj is null");
    }
}