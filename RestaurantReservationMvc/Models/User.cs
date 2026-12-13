using System.ComponentModel.DataAnnotations;

namespace RestaurantReservationMvc.Models;

public class User
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Full name")]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Role { get; set; } = "Customer";

    [StringLength(450)]
    public string? IdentityUserId { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
