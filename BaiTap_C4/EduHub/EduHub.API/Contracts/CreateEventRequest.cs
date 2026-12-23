using System.ComponentModel.DataAnnotations;
using EduHub.API.Validation;

namespace EduHub.API.Contracts;

public class CreateEventRequest
{
    [Required(ErrorMessage = "Tên sự kiện không được để trống.")]
    [StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; init; } = string.Empty;

    [Required]
    public Guid ClubId { get; init; }

    [StringLength(200)]
    public string Location { get; init; } = "Online";

    [FutureDate]
    public DateTime StartTime { get; init; }

    [Range(1, 10000, ErrorMessage = "Capacity phải lớn hơn 0.")]
    public int Capacity { get; init; } = 100;
}