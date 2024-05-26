using Microsoft.EntityFrameworkCore;

namespace MP05;

public class Program
{
    public static void Main()
    {
        try
        {
            using var context = new Context();
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
                
            var customer1 = new Customer { Name = "John", Surname = "Smith", Email = "john.smith@example.com" };
            var customer2 = new Customer { Name = "Jane", Surname = "Doe", Email = "jane.doe@example.com" };
            var customer3 = new Customer { Name = "Alice", Surname = "Johnson", Email = "alice.johnson@example.com" };
                
            var car1 = new Car { Brand = "Toyota", Model = "Corolla", PlateNumber = "YAZ281", PricePerDay = 100, FuelType = "Gasoline" };
            var car2 = new Car { Brand = "Ford", Model = "Focus", PlateNumber = "YAZ282", PricePerDay = 120, FuelType = "Diesel" };
            var car3 = new Car { Brand = "Tesla", Model = "Model 3", PlateNumber = "YAZ481", PricePerDay = 200, FuelType = "Electric" };
                
            var motorcycle1 = new Motorcycle { Brand = "Honda", Model = "CBR600RR", PlateNumber = "GDX821", PricePerDay = 80, HasWindshield = false, HasSidecar = false };
            var motorcycle2 = new Motorcycle { Brand = "Harley-Davidson", Model = "Sportster", PlateNumber = "GDX823",  PricePerDay = 150, HasWindshield = true, HasSidecar = false };
            var motorcycle3 = new Motorcycle { Brand = "Ural", Model = "Gear Up", PlateNumber = "GDX825", PricePerDay = 200, HasWindshield = true, HasSidecar = true };
                
            var rental1 = new Rental { Customer = customer1, Vehicle = car1, StartDate = new DateTime(2024, 1, 1), ReturnDate = new DateTime(2025, 1, 5) };
            var rental2 = new Rental { Customer = customer2, Vehicle = motorcycle2, StartDate = new DateTime(2024, 2, 1), ReturnDate = new DateTime(2024, 2, 5) };
            var rental3 = new Rental { Customer = customer3, Vehicle = car3, StartDate = new DateTime(2024, 3, 1), ReturnDate = new DateTime(2024, 3, 5) };
            var rental4 = new Rental { Customer = customer1, Vehicle = motorcycle1, StartDate = new DateTime(2024, 4, 1), ReturnDate = new DateTime(2024, 4, 5) };
            var rental5 = new Rental { Customer = customer2, Vehicle = car2, StartDate = new DateTime(2024, 5, 1), ReturnDate = new DateTime(2024, 5, 5) };
            var rental6 = new Rental { Customer = customer3, Vehicle = motorcycle3, StartDate = new DateTime(2024, 6, 1), ReturnDate = new DateTime(2024, 6, 5) };
                
            context.Customers.AddRange(customer1, customer2, customer3);
            context.Vehicles.AddRange(car1, car2, car3, motorcycle1, motorcycle2, motorcycle3);
            context.Rentals.AddRange(rental1, rental2, rental3, rental4, rental5, rental6);
            context.SaveChanges();
                
            var rentals = context.Rentals
                .Include(r => r.Customer)
                .Include(r => r.Vehicle)
                .ToList();
           
            foreach (var rental in rentals)
            {
                Console.WriteLine($"Customer: {rental.Customer.Name} {rental.Customer.Surname}, Vehicle: {rental.Vehicle.Brand} {rental.Vehicle.Model} ({rental.Vehicle.PlateNumber}), Rental Date: {rental.StartDate.ToLocalTime()}, Return Date: {rental.ReturnDate.ToLocalTime()}, Rented for: {(rental.ReturnDate - rental.StartDate).TotalDays} days, Total price: ${rental.Vehicle.PricePerDay * (rental.ReturnDate - rental.StartDate).Days}");
            }  
                
        } catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
        
    }
}

