namespace MP04.Subset;

public class Rental
{
    private Employee _manager;
    private List<Employee> _employees = new List<Employee>();
    
    public string Name { get; private set; }
    public Employee Manager
    {
        get { return _manager; }
        set
        {
            if (!_employees.Contains(value))
                throw new ArgumentException("Manager must be an employee of the rental.");
            _manager = value;
        }
    }
    
    public IReadOnlyList<Employee> Employees => _employees.AsReadOnly();
    
    public Rental(string name)
    {
        Name = name;
    }
    
    public void AddEmployee(Employee employee)
    {
        if (_employees.Contains(employee))
            throw new ArgumentException("Employee already works in this rental.");
        _employees.Add(employee);
    }
    
    public void RemoveEmployee(Employee employee)
    {
        if (!_employees.Contains(employee))
            throw new ArgumentException("Employee does not work in this rental.");
        _employees.Remove(employee);
    }
    
    public override string ToString()
    {
        return $"Rental {Name} managed by {Manager} with {Employees.Count} employees.";
    }
}