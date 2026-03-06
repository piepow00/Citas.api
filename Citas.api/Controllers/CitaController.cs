using Citas.api.Servicio;
using Citas.Application.Commands;
using Citas.Application.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Citas.api.Controllers
{
    [JwtAuthorize]
    [RoutePrefix("api/citas")]
    public class CitaController : ApiController
    {
        private readonly IMediator _mediator;

        public CitaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("CrearCita")]
        public async Task<IHttpActionResult> CrearMedico(CrearCitaCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(id);
        }

        [HttpGet]
        [Route("ObtenerCitas")]
        public async Task<IHttpActionResult> ObtenerCitas()
        {
            var result = await _mediator.Send(
                new ObtenerCitasQuery { });

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpDelete]
        [Route("EliminarByid")]
        public async Task<IHttpActionResult> EliminarCita(EliminarCitaCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(id);
        }

        [HttpPut]
        [Route("ActualizarEstadoCitaByid")]
        public async Task<IHttpActionResult> ActualizarEstado(int id, ActualizarEstadoCommand command)
        {
            if (id != command.Id)
                return BadRequest("Id no coincide");

            var result = await _mediator.Send(command);

            if (!result)
                return NotFound();

            return Ok(result);
        }
    }
}