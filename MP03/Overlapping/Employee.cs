namespace MP3.Overlapping;


public class Employee
{
    private string firstName;
    private string lastName;
    private DateTime birthDate;
    private CarrerStage careerStage;
    private bool drivingLicense;
    private int customerID;
    private HashSet<CarrerStage> Carrer = new HashSet<CarrerStage>();
    
    public Employee(string firstName, string lastName, DateTime birthDate, CarrerStage careerStage)
    {
        this.firstName = firstName;
        this.lastName = lastName;
        this.birthDate = birthDate;
        this.careerStage = careerStage;
        
        Carrer.Add(CarrerStage.Manager);
        Carrer.Add(CarrerStage.Driver);
    }
    
    public string FirstName { get => firstName; set => firstName = value; }
    public string LastName { get => lastName; set => lastName = value; }
    public DateTime BirthDate { get => birthDate; set => birthDate = value; }
    public bool HasDrivingLicense() => drivingLicense;
    public void SetDrivingLicense(bool hasLicense) => drivingLicense = hasLicense;
    public int GetCustomerID() => customerID;
    public void SetCustomerID(int id) => customerID = id;
    public HashSet<CarrerStage> GetCurrentPossition() => Carrer;
}