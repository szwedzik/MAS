using MP02;

/**
 * Autor: Paweł Łukasiewicz
 * indeks: s24497
 */

class Program
{
    static void Main(string[] args)
    {
        // Tworzenie instancji wypożyczalni
        RentalAgency rentalAgency = new RentalAgency();

        // Dodanie samochodów do wypożyczalni
        Car car1 = new Car { CarId = 1, Brand = "Toyota", Model = "Corolla", PlateNumber ="WPR8271", Year = 2020 };
        Car car2 = new Car { CarId = 2, Brand = "Honda", Model = "Civic", PlateNumber ="WPR8271", Year = 2019 };

        rentalAgency.AddCar(car1);
        rentalAgency.AddCar(car2);

        // Tworzenie klienta
        Customer customer = new Customer { CustomerId = 1, Name = "John Doe", Email = "john@example.com" };

        // Wypożyczenie samochodu przez klienta
        DateTime rentalDate = DateTime.Today;
        DateTime returnDate = rentalDate.AddDays(7);
        decimal rentalCost = 200; // Koszt wypożyczenia

        rentalAgency.RentCar(customer, car1, rentalDate, returnDate, rentalCost);

        // Wyświetlenie informacji o dostępnych samochodach
        Console.WriteLine("Available cars:");
        foreach (var car in rentalAgency.availableCars)
        {
            Console.WriteLine(car);
        }
    }
}