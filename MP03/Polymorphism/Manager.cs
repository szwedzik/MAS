namespace MP3.Polymorphism;

public class Manager : Employee
{
    private float retirementFund;

    // konstruktor
    public Manager(string firstName, string lastName, DateTime dateOfBirth, float retirementFund)
        : base(firstName, lastName, dateOfBirth)
    {
        this.retirementFund = retirementFund;
    }

    // gettery i settery
    public float GetRetirementFund()
    {
        return retirementFund;
    }

    public void SetRetirementFund(float fund)
    {
        this.retirementFund = fund;
    }

    // implementacja metody abstrakcyjnej z klasy Employee
    public override float GetIncome()
    {
        return GetRetirementFund();
    }
}