namespace MP3.MulitpleAspects;

public class Driver : Customer
{
    private bool isLicensed;
    private float hourlyRate;

    public override CarrerStage CarrerStage => CarrerStage.Driver;
    public override Gender Gender { get; }

    public Driver(string firstName, string lastName, DateTime dateOfBirth, Gender gender, bool isLicensed, float hourlyRate)
        : base(firstName, lastName, dateOfBirth, gender)
    {
        this.isLicensed = isLicensed;
        this.hourlyRate = hourlyRate;
        Gender = gender;
    }

    public override float GetIncome()
    {
        return hourlyRate;
    }
}