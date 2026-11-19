using System.ComponentModel.DataAnnotations;

namespace NapoliCenter.Models;

public class BookingFormModel
{
    [Required(ErrorMessage = "Booking.Error.Name")]
    [StringLength(100, ErrorMessage = "Booking.Error.NameLength")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Booking.Error.Email")]
    [EmailAddress(ErrorMessage = "Booking.Error.EmailInvalid")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Booking.Error.Phone")]
    [Phone(ErrorMessage = "Booking.Error.PhoneInvalid")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Booking.Error.Date")]
    [DataType(DataType.Date)]
    public DateTime BookingDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Booking.Error.Time")]
    public string BookingTime { get; set; } = string.Empty;

    [Range(1, 12, ErrorMessage = "Booking.Error.Guests")]
    public int Guests { get; set; } = 2;

    [StringLength(500, ErrorMessage = "Booking.Error.MessageLength")]
    public string? Message { get; set; }
}