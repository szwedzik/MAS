namespace MP3.Polymorphism;

public class Driver : Employee
{
    private bool hasDriverLicense;
    private float salary;

    // konstruktor
    public Driver(string firstName, string lastName, DateTime birthDate, bool hasDriverLicense, float salary)
        : base(firstName, lastName, birthDate)
    {
        this.hasDriverLicense = hasDriverLicense;
        this.salary = salary;
    }

    // implementacja metody abstrakcyjnej z klasy Employee
    public override float GetIncome()
    {
        return GetSalary();
    }

    // gettery i settery
    public float GetSalary()
    {
        return salary;
    }

    public void SetSalary(float salary)
    {
        this.salary = salary;
    }
}