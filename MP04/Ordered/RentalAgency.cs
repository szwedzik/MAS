namespace MP04.Ordered;

public class RentalAgency
{
    private Employee _manager;
    private List<Employee> _employees = new List<Employee>();
    private List<Reservation> _reservations = new List<Reservation>();

    public string Name { get; private set; }
    public Employee Manager
    {
        get { return _manager; }
        set
        {
            if (!_employees.Contains(value))
                throw new ArgumentException("Manager must be an employee of the rental agency.");
            _manager = value;
        }
    }

    public IReadOnlyList<Employee> Employees => _employees.AsReadOnly();
    public IReadOnlyList<Reservation> Reservations => _reservations.AsReadOnly();

    public RentalAgency(string name)
    {
        Name = name;
    }

    public void AddEmployee(Employee employee)
    {
        if (!_employees.Contains(employee))
        {
            _employees.Add(employee);
            employee.RentalAgency = this;
        }
    }

    public void AddReservation(Reservation reservation)
    {
        _reservations.Add(reservation);
        _reservations.Sort((r1, r2) => r1.Date.CompareTo(r2.Date));  // Ensure the reservations are ordered by date
    }

    public override string ToString()
    {
        return $"Rental Agency: {Name}, Manager: {Manager}, Number of employees: {_employees.Count}, Number of reservations: {_reservations.Count}";
    }
}