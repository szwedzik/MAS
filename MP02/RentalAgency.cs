namespace MP02;

/**
 * Autor: Paweł Łukasiewicz
 * indeks: s24497
 */

public class RentalAgency
{
    public List<Car> availableCars; // Dostępne samochody (Kompozycja)
    private List<RentDetails> rentDetails; // Szczegóły wypożyczeń
    
    public RentalAgency()
    {
        availableCars = new List<Car>();
        rentDetails = new List<RentDetails>();
    }
    
    // Metoda dodająca samochód do listy dostępnych samochodów
    public void AddCar(Car car)
    {
        availableCars.Add(car);
    }
    
    // Metoda do wypożyczania samochodu
    public void RentCar(Customer customer, Car car, DateTime rentalDate, DateTime returnDate, decimal rentalCost)
    {
        if (!availableCars.Contains(car))
        {
            Console.WriteLine("Car is not available for rent.");
            return;
        }

        availableCars.Remove(car);

        RentDetails rentDetail = new RentDetails
        {
            RentDetailsId = rentDetails.Count + 1,
            CustomerId = customer.CustomerId,
            CarId = car.CarId,
            RentalCost = rentalCost,
            RentalDate = rentalDate,
            ReturnDate = returnDate
        };

        rentDetails.Add(rentDetail);

        Console.WriteLine($"Car {car} rented by {customer} from {rentalDate.ToShortDateString()} to {returnDate.ToShortDateString()} for {rentalCost}$ per day. ({rentalCost * (returnDate - rentalDate).Days}$ total)");
    }
}