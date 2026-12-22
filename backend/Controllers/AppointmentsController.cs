using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using ClinicFlow.Services;
using ClinicFlow.DTOs;

namespace ClinicFlow.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppointmentService service;

        public AppointmentsController(AppointmentService service)
        {
            this.service = service;
        }

        // GET All
        [HttpGet]
        [ProducesResponseType<AppointmentListDto>(StatusCodes.Status200OK)]
        public ActionResult GetMany([FromQuery] AppointmentQueryDto query)
        {
            return Ok(service.GetMany(query));
        }

        // GET By ID
        [HttpGet("{id:int}")]
        [ProducesResponseType<AppointmentReadDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult GetOne(int id)
        {
            var dto = service.GetOne(id);

            if (dto is null)
            {
                return NotFound();
            }

            return Ok(dto);
        }

        // POST
        [HttpPost]
        [ProducesResponseType<AppointmentReadDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "APP_ADMIN,FRONT_OFFICE")]
        public ActionResult Create(AppointmentCreateDto fromReq)
        {
            var dto = service.Create(fromReq);

            return CreatedAtAction(
                nameof(GetOne),
                new { id = dto.Id },
                dto
            );
        }

        // PATCH
        [HttpPatch("{id:int}")]
        [ProducesResponseType<AppointmentReadDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "APP_ADMIN,FRONT_OFFICE")]
        public ActionResult Update(int id, AppointmentUpdateDto fromReq)
        {
            var dto = service.Update(id, fromReq);

            if (dto is null)
            {
                return NotFound();
            }

            return Ok(dto);
        }
    }
}