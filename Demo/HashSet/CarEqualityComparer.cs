namespace Demo.HashSet;

internal class CarEqualityComparer : IEqualityComparer<Car>
{
    public bool Equals(Car? x, Car? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null) return false;
        if (y is null) return false;
        if (x.GetType() != y.GetType()) return false;
        return x.Id == y.Id && x.Name == y.Name;
    }

    public int GetHashCode(Car obj)
    {
        return HashCode.Combine(obj.Id, obj.Name);
    }
}