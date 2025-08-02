namespace Demo.Dictionary;

internal class Employee : IComparable<Employee> , IEqualityComparer<Employee>
{

    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Salary { get; set; }
    
    public Employee(int id, string name, decimal salary)
    {
        Id = id;
        Name = name;
        Salary = salary;
    }
    public override string ToString()
    {
        return $"{Id}, {Name}, {Salary}";
    }

    public int CompareTo(Employee? other)
    {
        if (ReferenceEquals(this, other)) return 0;
        if (other is null) return 1;
        return Id.CompareTo(other.Id);
    }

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