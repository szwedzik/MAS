namespace MP04.Subset;

public class Employee
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Surname { get; private set; }
    
    public Employee(int id, string name, string surname)
    {
        Id = id;
        Name = name;
        Surname = surname;
    }
    
    public override string ToString()
    {
        return $"Employee {Name} {Surname} with ID: {Id}";
    }
}