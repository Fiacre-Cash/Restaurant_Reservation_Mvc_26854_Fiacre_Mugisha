using System.ComponentModel.DataAnnotations;

namespace RestaurantReservationMvc.Models;

public class Reservation
{
    public int Id { get; set; }

    [StringLength(20)]
    [Display(Name = "Reference number")]
    public string RefNumber { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Guest name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, Phone, StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    [Display(Name = "Reservation date")]
    public DateTime Date { get; set; } = DateTime.Today.AddDays(1);

    [Required, DataType(DataType.Time)]
    [Display(Name = "Reservation time")]
    public TimeOnly Time { get; set; } = new(19, 0);

    [Range(1, 20)]
    public int Guests { get; set; } = 2;

    [Range(1, 50)]
    [Display(Name = "Table number")]
    public int TableNumber { get; set; } = 1;

    [Required, StringLength(20)]
    public string Seating { get; set; } = "Any";

    [StringLength(50)]
    public string? Occasion { get; set; }

    [StringLength(500)]
    [Display(Name = "Special requests")]
    public string? SpecialRequests { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "Pending";

    public int UserId { get; set; }
    public User? User { get; set; }
}
