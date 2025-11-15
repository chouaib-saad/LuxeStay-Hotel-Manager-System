using System;
using System.ComponentModel.DataAnnotations;

namespace HotelApp.Models;

public class Reservation
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Client")]
    public int ClientId { get; set; }

    [Required]
    [Display(Name = "Room")]
    public int ChambreId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Check-in")]
    public DateTime CheckIn { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Check-out")]
    public DateTime CheckOut { get; set; }

    [Required]
    [DataType(DataType.Currency)]
    [Display(Name = "Total Price")]
    public decimal TotalPrice { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime CreatedAt { get; set; }

    public Client? Client { get; set; }
    public Chambre? Chambre { get; set; }
}
