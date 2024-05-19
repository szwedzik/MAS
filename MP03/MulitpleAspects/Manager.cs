namespace MP3.MulitpleAspects;

public class Manager : Customer
{
    private float salary;

    public override CarrerStage CarrerStage => CarrerStage.Manager;
    public override Gender Gender { get; }

    public Manager(string firstName, string lastName, DateTime dateOfBirth, Gender gender, float salary)
        : base(firstName, lastName, dateOfBirth, gender)
    {
        this.salary = salary;
        Gender = gender;
    }

    public override float GetIncome()
    {
        return salary;
    }
}