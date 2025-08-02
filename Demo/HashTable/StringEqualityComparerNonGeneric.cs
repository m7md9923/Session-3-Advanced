using System.Collections;

namespace Demo.HashTable;

internal class StringEqualityComparerNonGeneric : IEqualityComparer
{
    public bool Equals(object? x, object? y)
    {
        string? X = x as string;
        string? Y = y as string;
        return X?.ToLower().Equals(Y.ToLower()) ?? false;
    }

    public int GetHashCode(object obj)
    {
        string? X = obj as string;
        return X?.GetHashCode() ?? throw new Exception("obj is null"); 
    }
}