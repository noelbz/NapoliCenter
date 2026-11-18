namespace NapoliCenter.Data;

public class Booking
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime BookingDate { get; set; }
    public string BookingTime { get; set; } = string.Empty;
    public int Guests { get; set; }
    public string? Message { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}