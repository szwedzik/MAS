using P_Employee = MP3.Polymorphism.Employee;
using P_Driver = MP3.Polymorphism.Driver;
using P_Customer = MP3.Polymorphism.Customer;

using O_Employee = MP3.Overlapping.Employee;
using O_CarrerStage = MP3.Overlapping.CarrerStage;

using MP_Employee = MP3.MultipleInheritance.Employee;

using D_Vehicle = MP3.Dynamic.Vehicle;
using D_Car = MP3.Dynamic.Car;
using D_Bike = MP3.Dynamic.Bike;

using MA_Customer = MP3.MulitpleAspects.Customer;
using MA_Manager = MP3.MulitpleAspects.Manager;
using MA_Driver = MP3.MulitpleAspects.Driver;
using MA_Renter = MP3.MulitpleAspects.Renter;
using MA_Gender = MP3.MulitpleAspects.Gender;

namespace MP3;

class Program
{
    static void Main(string[] args)
    {
        Polymorphism();
        Overlapping();
        MultipleInheritance();
        Dynamic();
        MulitpleAspects();
    }
    
    // Polimorfizm
    static void Polymorphism()
    {
        Console.WriteLine("Polymorphism:\n");
        P_Employee employee1 = new P_Driver("John", "Smith", new DateTime(1990, 12, 20), true, 4000.0f);
        P_Employee employee2 = new P_Customer("Adam", "Black", new DateTime(1995, 10, 18), 1212, 2000.0f);

        Console.WriteLine("Driver earns: $" + employee1.GetIncome());
        Console.WriteLine("Customer receives discount: $" + employee2.GetIncome());

        Console.WriteLine();
    }
    
    // Overlapping
    static void Overlapping()
    {
        Console.WriteLine("Overlapping:\n");
        O_Employee employee =
            new O_Employee("John", "Doe", new DateTime(1994, 9, 14), O_CarrerStage.Driver);

        try
        {
            Console.WriteLine("Does employee have a driver license? : " + employee.HasDrivingLicense());
            Console.WriteLine("Employee ID: " + employee.GetCustomerID());
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
    
    //MultipleInheritance
    static void MultipleInheritance()
    {
        Console.WriteLine("\nMultiple Inheritance:\n");
        MP_Employee employee = new MP_Employee("John", "Doe", new DateTime(1994, 9, 14), 4000.0f);

        Console.WriteLine(employee);
    }
    
    //Dynamic
    static void Dynamic()
    {
        Console.WriteLine("\nDynamic:\n");
        
        D_Vehicle vehicle = new D_Car("Audi", "A4", 2010, 20000.0, 5, true);
        D_Vehicle vehicle2 = new D_Bike("Ducati", "Monster", 2019, 12000, 6, true);
        Console.WriteLine("Car: " + vehicle);
        Console.WriteLine("Bike: " + vehicle2);
        
        Console.WriteLine("Rental cost for car: $" + vehicle.CalculateRentalCost());
        Console.WriteLine("Rental cost for bike: $" + vehicle2.CalculateRentalCost());
    }
    
    //MulitpleAspects
    static void MulitpleAspects()
    {
        Console.WriteLine("\nMultiple Aspects:\n");
        MA_Customer customer = new MA_Manager("John", "Smith", new DateTime(1980, 5, 10), MA_Gender.Male, 5000);
        MA_Customer customer2 = new MA_Driver("Alice", "Johnson", new DateTime(1992, 8, 15), MA_Gender.Female, true, 20);
        MA_Customer customer3 = new MA_Renter("Bob", "Brown", new DateTime(1975, 3, 20), MA_Gender.Male, 1001, 10);
        
        // Wyświetlanie informacji o klientach
        Console.WriteLine(customer);
        Console.WriteLine(customer2);
        Console.WriteLine(customer3);
        
        Console.WriteLine("Income for " + customer.GetType().Name + ": $" + customer.GetIncome());
        Console.WriteLine("Income for " + customer2.GetType().Name + ": $" + customer2.GetIncome());
        Console.WriteLine("Income for " + customer3.GetType().Name + ": $" + customer3.GetIncome());
        
    }
}