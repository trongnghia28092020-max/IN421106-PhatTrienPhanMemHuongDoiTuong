using System.ComponentModel.DataAnnotations;

namespace EduHub.API.Contracts;

public class RegisterEventRequest
{
    [Required]
    public Guid MemberId { get; init; }
}