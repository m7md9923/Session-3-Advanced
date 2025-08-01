namespace Demo.Dictionary;

internal class IdEQualityComparer :  IEqualityComparer<Employee>
{
    public bool Equals(Employee? x, Employee? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null) return false;
        if (y is null) return false;
        if (x.GetType() != y.GetType()) return false;
        return x.Id == y.Id && x.Name == y.Name && x.Salary == y.Salary;
    }

    public int GetHashCode(Employee obj)
    {
        return HashCode.Combine(obj.Id, obj.Name, obj.Salary);
    }
}