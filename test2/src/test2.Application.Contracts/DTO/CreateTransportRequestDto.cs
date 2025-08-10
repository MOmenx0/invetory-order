using System;
using System.ComponentModel.DataAnnotations;

namespace test2.DTO;

public class CreateTransportRequestDto
{
    [Required]
    public Guid ClientId { get; set; } 

    [Required]
    [MaxLength(200)]
    public string Origin { get; set; } 

    [Required]
    [MaxLength(200)]
    public string Destination { get; set; } 

    [Required]
    public DateTime RequestedDate { get; set; }

    [Range(0.1, double.MaxValue, ErrorMessage = "MaxVolume must be positive")]
    public decimal MaxVolumeCubicM { get; set; }

    [Range(0.1, double.MaxValue, ErrorMessage = "MaxWeight must be positive")]
    public decimal MaxWeightKg { get; set; } 
}