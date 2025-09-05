using System;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MottuChallenge.Application.Features.Rentals.Commands.CreateRental;
using MottuChallenge.Domain.Exceptions;
using MottuChallenge.Domain.Enums;

namespace MottuChallenge.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RentalsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RentalsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Alugar uma moto
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateRental([FromBody] CreateRentalCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetRentalById), new { id = result.Id }, result);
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
        /// Consultar locação por id
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRentalById(Guid id)
        {
            try
            {
                // TODO: Implement get rental by id query
                return Ok(new { message = "Not implemented yet" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        /// <summary>
        /// Informar data de devolução e calcular valor
        /// </summary>
        [HttpPut("{id}/devolucao")]
        public async Task<IActionResult> ReturnRental(Guid id, [FromBody] ReturnRentalRequest request)
        {
            try
            {
                // TODO: Implement return rental command
                // var command = new ReturnRentalCommand { RentalId = id, ReturnDate = request.ReturnDate };
                // var result = await _mediator.Send(command);
                
                return Ok(new { message = "Not implemented yet" });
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

    public class ReturnRentalRequest
    {
        public DateTime ReturnDate { get; set; }
    }
}

