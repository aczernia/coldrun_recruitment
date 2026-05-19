using System.ComponentModel.DataAnnotations;
using MediatR;
using Trucks.Application.Dtos;

namespace Trucks.Application.Commands
{
    public record AddTruckCommand(
        [Required]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Code must be alphanumeric.")]
        string Code,

        [Required]
        [MaxLength(100)]
        string Name,

        [MaxLength(500)]
        string? Description) : IRequest<CreateTruckOutputModel>;
}
