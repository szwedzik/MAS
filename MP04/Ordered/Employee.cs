namespace MP04.Ordered;

public class Employee
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Surname { get; private set; }
    public RentalAgency RentalAgency { get; set; } 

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