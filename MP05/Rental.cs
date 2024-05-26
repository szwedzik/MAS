using System.ComponentModel.DataAnnotations;

namespace MP05;

public class Rental
{
    [Key]
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; }
    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ReturnDate { get; set; }
}