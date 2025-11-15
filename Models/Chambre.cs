using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HotelApp.Models;

public class Chambre
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Room Number")]
    public string RoomNumber { get; set; } = null!;

    [Required]
    [StringLength(100)]
    [Display(Name = "Type")]
    public string Type { get; set; } = null!;

    [Required]
    [DataType(DataType.Currency)]
    [Display(Name = "Price per Night")]
    public decimal PricePerNight { get; set; }

    [Display(Name = "Available")]
    public bool IsAvailable { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime CreatedAt { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
