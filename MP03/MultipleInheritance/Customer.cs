namespace MP3.MultipleInheritance;

public abstract class Customer
{
    public string FirstName { get; protected set; }
    public string LastName { get; protected set; }
    protected DateTime dateOfBirth;

    public Customer(string firstName, string lastName, DateTime dateOfBirth)
    {
        FirstName = firstName;
        LastName = lastName;
        this.dateOfBirth = dateOfBirth;
    }

    public abstract float GetIncome();

    public override string ToString()
    {
        return GetType().Name + ": " + FirstName + " " + LastName;
    }
}