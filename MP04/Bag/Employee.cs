namespace MP04.Bag;

public class Employee
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Surname { get; private set; }
    
    public Employee(int id, string firstName, string lastName)
    {
        Id = id;
        Name = firstName;
        Surname = lastName;
    }
    
    public override string ToString()
    {
        return $"{Name} {Surname}";
    }
}