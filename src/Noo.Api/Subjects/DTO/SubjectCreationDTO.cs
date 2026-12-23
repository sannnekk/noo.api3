using System.ComponentModel.DataAnnotations;

namespace Noo.Api.Subjects.DTO;

public record SubjectCreationDTO
{
    [Required]
    [MinLength(1)]
    [MaxLength(63)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Color must be a valid hex color code.")]
    public string Color { get; init; } = string.Empty;
}
