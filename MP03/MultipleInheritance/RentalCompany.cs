namespace MP3.MultipleInheritance;

public class RentalCompany : IVehicleRental
{
    private List<Vehicle> vehicles;
    private List<RentalAgreement> rentalAgreements;

    public RentalCompany()
    {
        vehicles = new List<Vehicle>();
        rentalAgreements = new List<RentalAgreement>();
    }

    public void RentVehicle(Customer customer, Vehicle vehicle, DateTime rentalDate, DateTime returnDate)
    {
        RentalAgreement rentalAgreement = new RentalAgreement(customer, vehicle, rentalDate, returnDate);
        rentalAgreements.Add(rentalAgreement);
        Console.WriteLine($"Vehicle {vehicle.Brand} {vehicle.Model} rented by {customer.FirstName} {customer.LastName} from {rentalDate.ToShortDateString()} to {returnDate.ToShortDateString()}");
    }

    public void ReturnVehicle(Vehicle vehicle)
    {
        RentalAgreement rentalAgreement = rentalAgreements.Find(agreement => agreement.Vehicle == vehicle);
        if (rentalAgreement != null)
        {
            rentalAgreements.Remove(rentalAgreement);
            Console.WriteLine($"Vehicle {vehicle.Brand} {vehicle.Model} returned.");
        }
        else
        {
            Console.WriteLine($"Vehicle {vehicle.Brand} {vehicle.Model} is not rented out.");
        }
    }

    public float CalculateRentalCost(Vehicle vehicle, DateTime rentalDate, DateTime returnDate)
    {
        // Obliczanie kosztu wynajmu - przykładowa implementacja, załóżmy stałą opłatę za dzień
        TimeSpan rentalPeriod = returnDate - rentalDate;
        float totalDays = (float)rentalPeriod.TotalDays;
        return totalDays * vehicle.RentalPrice;
    }

    
}