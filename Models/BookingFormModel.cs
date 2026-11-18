using System.ComponentModel.DataAnnotations;

namespace NapoliCenter.Models;

public class BookingFormModel
{
    [Required(ErrorMessage = "Ange ditt namn")]
    [StringLength(100)]
    [Display(Name = "Namn")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ange din e-post")]
    [EmailAddress(ErrorMessage = "Ange en giltig e-postadress")]
    [Display(Name = "E-post")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ange ditt telefonnummer")]
    [Phone(ErrorMessage = "Ange ett giltigt telefonnummer")]
    [Display(Name = "Telefon")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Välj ett datum")]
    [DataType(DataType.Date)]
    [Display(Name = "Datum")]
    public DateTime BookingDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Välj en tid")]
    [Display(Name = "Tid")]
    public string BookingTime { get; set; } = string.Empty;

    [Range(1, 12, ErrorMessage = "Vi tar emot 1–12 personer. Större sällskap? Ring oss!")]
    [Display(Name = "Antal personer")]
    public int Guests { get; set; } = 2;

    [StringLength(500)]
    [Display(Name = "Meddelande (valfritt)")]
    public string? Message { get; set; }
}