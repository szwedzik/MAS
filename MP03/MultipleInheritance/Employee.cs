namespace MP3.MultipleInheritance;

public class Employee : Customer
{
    private float salary;

    public Employee(string firstName, string lastName, DateTime dateOfBirth, float salary)
        : base(firstName, lastName, dateOfBirth)
    {
        this.salary = salary;
    }

    public override float GetIncome()
    {
        return salary;
    }
}