namespace MP3.MulitpleAspects;

public class Renter : Customer
{
    private int renterID;
    private float rentalDiscount;

    public override CarrerStage CarrerStage => CarrerStage.Renter;
    public override Gender Gender { get; }

    public Renter(string firstName, string lastName, DateTime dateOfBirth, Gender gender, int renterID, float rentalDiscount)
        : base(firstName, lastName, dateOfBirth, gender)
    {
        this.renterID = renterID;
        this.rentalDiscount = rentalDiscount;
        Gender = gender;
    }

    public override float GetIncome()
    {
        return rentalDiscount;
    }
}