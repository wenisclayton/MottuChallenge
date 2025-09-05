using System;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MottuChallenge.Application.Features.Motorcycles.Commands.CreateMotorcycle;
using MottuChallenge.Application.Features.Motorcycles.Commands.UpdateLicensePlate;
using MottuChallenge.Application.Features.Motorcycles.Commands.DeleteMotorcycle;
using MottuChallenge.Application.Features.Motorcycles.Queries.GetMotorcycles;
using MottuChallenge.Application.Features.Motorcycles.Queries.GetMotorcycleById;
using MottuChallenge.Domain.Exceptions;

namespace MottuChallenge.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MotorcyclesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MotorcyclesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Cadastrar uma nova moto
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateMotorcycle([FromBody] CreateMotorcycleCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetMotorcycleById), new { id = result.Id }, result);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        /// <summary>
        /// Consultar motos existentes
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetMotorcycles([FromQuery] string? licensePlate = null)
        {
            try
            {
                var query = new GetMotorcyclesQuery { LicensePlate = licensePlate ?? string.Empty };
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        /// <summary>
        /// Consultar motos existentes por id
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMotorcycleById(Guid id)
        {
            try
            {
                var query = new GetMotorcycleByIdQuery { MotorcycleId = id };
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (DomainException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        /// <summary>
        /// Modificar a placa de uma moto
        /// </summary>
        [HttpPut("{id}/placa")]
        public async Task<IActionResult> UpdateLicensePlate(Guid id, [FromBody] UpdateLicensePlateRequest request)
        {
            try
            {
                var command = new UpdateLicensePlateCommand 
                { 
                    MotorcycleId = id, 
                    NewLicensePlate = request.NewLicensePlate 
                };
                await _mediator.Send(command);
                return NoContent();
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        /// <summary>
        /// Remover uma moto
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMotorcycle(Guid id)
        {
            try
            {
                var command = new DeleteMotorcycleCommand { MotorcycleId = id };
                await _mediator.Send(command);
                return NoContent();
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }
    }

    public class UpdateLicensePlateRequest
    {
        public required string NewLicensePlate { get; set; }
    }
}

