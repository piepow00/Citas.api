using Citas.Application.Dtos;
using Citas.Application.Queries;
using Citas.Domain.Interface;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Citas.Application.Handlers
{
    public class ObtenerCitasQueryHandler : IRequestHandler<ObtenerCitasQuery, List<CitaDto>>
    {
        private readonly ICitaRepository _repository;

        public ObtenerCitasQueryHandler(ICitaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CitaDto>> Handle(
            ObtenerCitasQuery request,
            CancellationToken cancellationToken)
        {
            var Citas = await _repository.GetAll();

            if (Citas == null)
                return null;
            var result = Citas.Select(c => new CitaDto
            {
                Id = c.Id,
                Estado = c.Estado,
                Fecha = c.Fecha,
                Lugar = c.Lugar,
                MedicoId = c.MedicoId,
                PacienteId = c.PacienteId
            }).ToList();
            return result;
        }
    }
}
