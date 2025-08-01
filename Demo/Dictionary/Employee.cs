namespace Demo.Dictionary;

internal class Employee : IComparable<Employee>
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
}