namespace MP04.Bag;

public class RentalAgency
{
    private List<Car> _cars = new();
    private List<Employee> _employees = new();
    
    public string Name { get; set; }
    
    public RentalAgency(string name)
    {
        Name = name;
    }
    
    public void AddCar(Car car)
    {
        if (!_cars.Contains(car))
        {
            _cars.Add(car);
        }
    }
    
    public void AddEmployee(Employee employee)
    {
        if (!_employees.Contains(employee))
        {
            _employees.Add(employee);
        }
    }
    
    public IReadOnlyList<Car> Cars => _cars.AsReadOnly();
    public IReadOnlyList<Employee> Employees => _employees.AsReadOnly();
    
    public override string ToString()
    {
        return $"Rental Agency: {Name}, Cars: {_cars.Count}, Employees: {_employees.Count}";
    }
}