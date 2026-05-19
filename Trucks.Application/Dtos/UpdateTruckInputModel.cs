using System.ComponentModel.DataAnnotations;
using Trucks.Domain;

namespace Trucks.Application.Dtos
{
    public record UpdateTruckInputModel(
        [Required]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Code must be alphanumeric.")]
        string Code,

        [Required]
        [MaxLength(100)]
        string Name,

        [MaxLength(500)]
        string? Description,

        TruckStatus? Status);
}
