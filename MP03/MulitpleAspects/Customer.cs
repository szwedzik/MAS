namespace MP3.MulitpleAspects;

public abstract class Customer
{
    protected string firstName;
    protected string lastName;
    protected DateTime dateOfBirth;
    protected Gender gender;

    public abstract CarrerStage CarrerStage { get; }
    public abstract Gender Gender { get; }

    public Customer(string firstName, string lastName, DateTime dateOfBirth, Gender gender)
    {
        this.firstName = firstName;
        this.lastName = lastName;
        this.dateOfBirth = dateOfBirth;
        this.gender = gender;
    }

    public abstract float GetIncome();

    public override string ToString()
    {
        return GetType().Name + ": " + firstName + " " + lastName;
    }
}