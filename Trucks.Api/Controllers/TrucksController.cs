using MediatR;
using Microsoft.AspNetCore.Mvc;
using Trucks.Application.Commands;
using Trucks.Application.Dtos;
using Trucks.Application.Queries;
using Trucks.Domain.Exceptions;

namespace Trucks.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrucksController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTruckInputModel request, CancellationToken cancellationToken)
        {
            try
            {
                var command = new AddTruckCommand(request.Code, request.Name, request.Description);
                var result = await _mediator.Send(command, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (DuplicateTruckCodeException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpDelete("{id:Guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                await _mediator.Send(new DeleteTruckCommand(id), cancellationToken);
            }
            catch (ObjectNotFoundException)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var trucks = await _mediator.Send(new GetAllTrucksQuery(), cancellationToken);
            return Ok(trucks);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] TruckQueryParameters queryParameters, CancellationToken cancellationToken)
        {
            var trucks = await _mediator.Send(new GetTrucksQuery(queryParameters), cancellationToken);
            return Ok(trucks);
        }

        [HttpGet("{id:Guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                var truck = await _mediator.Send(new GetTruckByIdQuery(id), cancellationToken);
                return Ok(truck);
            }
            catch (ObjectNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPut("{id:Guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTruckInputModel request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _mediator.Send(new UpdateTruckCommand(id, request.Code, request.Name, request.Description, request.Status), cancellationToken);
                return Ok(result);
            }
            catch (ObjectNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidTruckStatusTransitionException ex)
            {
                return Conflict(new { error = ex.Message });
            }
            catch (DuplicateTruckCodeException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }
    }
}