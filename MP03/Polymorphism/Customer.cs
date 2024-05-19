namespace MP3.Polymorphism;

public class Customer : Employee
{
    private int customerID;
    private float rentalDiscount;

    // konstruktor
    public Customer(string firstName, string lastName, DateTime birthDate, int customerID, float rentalDiscount)
        : base(firstName, lastName, birthDate)
    {
        this.customerID = customerID;
        this.rentalDiscount = rentalDiscount;
    }

    // gettery i settery
    public float GetRentalDiscount()
    {
        return rentalDiscount;
    }

    public void SetRentalDiscount(float discount)
    {
        this.rentalDiscount = discount;
    }

    // implementacja metody abstrakcyjnej z klasy Employee
    public override float GetIncome()
    {
        return GetRentalDiscount();
    }
}