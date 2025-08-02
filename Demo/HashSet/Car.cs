namespace Demo.HashSet;

internal class Car : IEquatable<Car>
{

    public int Id { get; set; }
    public string Name { get; set; }
    public decimal speed { get; set; }

    public override string ToString()
    {
        return $"{Id} , {Name} , {speed}";
    }

    public Car(int id, string name, decimal speed)
    {
        Id = id;
        Name = name;
        this.speed = speed;
    }

    public bool Equals(Car? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id == other.Id && Name == other.Name && speed == other.speed;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Name, speed);
    }
}
