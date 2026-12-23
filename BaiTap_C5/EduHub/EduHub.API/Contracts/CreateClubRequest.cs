using System.ComponentModel.DataAnnotations;

namespace EduHub.API.Contracts;

public class CreateClubRequest
{
    [Required(ErrorMessage = "Tên câu lạc bộ không được để trống.")]
    [StringLength(150)]
    public string Name { get; init; } = string.Empty;

    [StringLength(500)]
    public string Description { get; init; } = string.Empty;
}