namespace MP3.MultipleInheritance;

public interface IVehicleRental
{
    void RentVehicle(Customer customer, Vehicle vehicle, DateTime rentalDate, DateTime returnDate);
    void ReturnVehicle(Vehicle vehicle);
    float CalculateRentalCost(Vehicle vehicle, DateTime rentalDate, DateTime returnDate);
}