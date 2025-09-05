using System;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MottuChallenge.Application.Features.DeliveryDrivers.Commands.CreateDeliveryDriver;
using MottuChallenge.Domain.Exceptions;
using MottuChallenge.Domain.Enums;

namespace MottuChallenge.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeliveryDriversController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DeliveryDriversController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Cadastrar entregador
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateDeliveryDriver([FromBody] CreateDeliveryDriverCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetDeliveryDriverById), new { id = result.Id }, result);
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
        /// Enviar foto da CNH
        /// </summary>
        [HttpPost("{id}/cnh")]
        public async Task<IActionResult> UploadDriverLicenseImage(Guid id, IFormFile image)
        {
            try
            {
                if (image == null || image.Length == 0)
                {
                    return BadRequest(new { message = "Image file is required" });
                }

                var allowedExtensions = new[] { ".png", ".bmp" };
                var fileExtension = System.IO.Path.GetExtension(image.FileName).ToLowerInvariant();
                
                if (!Array.Exists(allowedExtensions, ext => ext == fileExtension))
                {
                    return BadRequest(new { message = "Only PNG and BMP files are allowed" });
                }

                // TODO: Implement upload driver license image command
                // var command = new UploadDriverLicenseImageCommand { DriverId = id, Image = image };
                // await _mediator.Send(command);
                
                return Ok(new { message = "Image uploaded successfully" });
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
        /// Get delivery driver by id (helper method)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDeliveryDriverById(Guid id)
        {
            try
            {
                // TODO: Implement get delivery driver by id query
                return Ok(new { message = "Not implemented yet" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }
    }
}

