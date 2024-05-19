namespace MP04.Bag;

public class Reservation
{
    public int Id { get; private set; }
    public DateTime Date { get; private set; }
    public RentalAgency RentalAgency { get; private set; }
    public Car Car { get; private set; }
    public Employee Employee { get; private set; }

    public Reservation(int id, DateTime date, RentalAgency rentalAgency, Car car, Employee employee)
    {
        Id = id;
        Date = date;
        RentalAgency = rentalAgency;
        Car = car;
        Employee = employee;
    }

    public override string ToString()
    {
        return $"Reservation ID: {Id}, Date: {Date}, Rental Agency: {RentalAgency.Name}, Car: {Car}, Employee: {Employee}";
    }
}