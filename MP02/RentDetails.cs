namespace MP02;

/**
 * Autor: Paweł Łukasiewicz
 * indeks: s24497
 */

public class RentDetails
{
    public int RentDetailsId { get; set; } // Identyfikator wypożyczenia
    public int CustomerId { get; set; } // Identyfikator klienta (Kwalifikowana asocjacja)
    public int CarId { get; set; } // Identyfikator samochodu (Kwalifikowana asocjacja)
    public decimal RentalCost { get; set; } // Koszt wypożyczenia (Asocjacja z atrybutem)
    public DateTime RentalDate { get; set; } // Data rozpoczęcia wypożyczenia
    public DateTime ReturnDate { get; set; } // Data zakończenia wypożyczenia
    
    public override string ToString()
    {
        return $"RentDetails ID: {RentDetailsId}, Rental Date: {RentalDate}, Return Date: {ReturnDate}, Cost: {RentalCost}";
    }
}