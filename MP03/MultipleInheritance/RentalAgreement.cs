namespace MP3.MultipleInheritance;

public class RentalAgreement
{
    public Customer Customer { get; }
    public Vehicle Vehicle { get; }
    public DateTime RentalDate { get; }
    public DateTime ReturnDate { get; }

    public RentalAgreement(Customer customer, Vehicle vehicle, DateTime rentalDate, DateTime returnDate)
    {
        Customer = customer;
        Vehicle = vehicle;
        RentalDate = rentalDate;
        ReturnDate = returnDate;
    }
}