namespace MP3.Polymorphism;

public abstract class Employee
{
    protected string firstName;
    protected string lastName;
    protected DateTime dateOfBirth;

    // konstruktor
    public Employee(string firstName, string lastName, DateTime dateOfBirth)
    {
        this.firstName = firstName;
        this.lastName = lastName;
        this.dateOfBirth = dateOfBirth;
    }

    // metoda abstrakcyjna
    public abstract float GetIncome();
}