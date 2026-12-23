using System.ComponentModel.DataAnnotations;

namespace EduHub.API.Validation;

public sealed class FutureDateAttribute : ValidationAttribute
{
    public FutureDateAttribute()
        : base("Ngày diễn ra phải lớn hơn thời điểm hiện tại.") { }

    public override bool IsValid(object? value)
        => value is DateTime dt && dt.ToUniversalTime() > DateTime.UtcNow;
}