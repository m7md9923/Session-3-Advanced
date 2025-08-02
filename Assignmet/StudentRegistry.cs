namespace Assignmet;

internal class StudentRegistry
{

    private SortedDictionary<int, string> students = new SortedDictionary<int, string>();

    public void AddOrUpdate(int id, string name)
    {
        students[id] = name;
        Console.WriteLine($"Added/Updated: ID={id}, Name=\"{name}\"");
    }
    
    public bool Remove(int id)
    {
        if (students.Remove(id))
        {
            Console.WriteLine($"Removed student with ID={id}");
            return true;
        }
        else
        {
            Console.WriteLine($"No student found with ID={id}");
            return false;
        }
    }

    public string GetName(int id)
    {
        if (students.TryGetValue(id, out var name))
            return name;
        else
            return null;  
    }

    public void PrintAll()
    {
        Console.WriteLine("Current students (sorted by ID):");
        foreach (var kv in students)
            Console.WriteLine($"  ID={kv.Key} → {kv.Value}");
    }
}