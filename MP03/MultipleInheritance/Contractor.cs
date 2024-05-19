namespace MP3.MultipleInheritance;

public class Contractor : Customer
{
    private string company;
    private float hourlyRate;

    public Contractor(string firstName, string lastName, DateTime dateOfBirth, string company, float hourlyRate)
        : base(firstName, lastName, dateOfBirth)
    {
        this.company = company;
        this.hourlyRate = hourlyRate;
    }

    public override float GetIncome()
    {
        return hourlyRate;
    }
}