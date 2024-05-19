namespace MP04.Ordered;

public class Reservation
{
    public int Id { get; private set; }
    public DateTime Date { get; private set; }
    public Employee Employee { get; private set; }

    public Reservation(int id, DateTime date, Employee employee)
    {
        Id = id;
        Date = date;
        Employee = employee;
    }

    public override string ToString()
    {
        return $"Reservation ID: {Id}, Date: {Date}, Employee: {Employee}";
    }
}