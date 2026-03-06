using Citas.Application.Commands;
using Citas.Domain.Contracts;
using Citas.Domain.Entities;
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
    public class CrearCitaCommandHandler : IRequestHandler<CrearCitaCommand, int>
    {
        private readonly ICitaRepository _repository;
        private readonly IPersonaService _personaService;

        public CrearCitaCommandHandler(ICitaRepository repository,
                           IPersonaService personaService)
        {
            _repository = repository;
            _personaService = personaService;
        }

        public async Task<int> Handle(CrearCitaCommand request, CancellationToken cancellationToken)
        {
            var pacienteExiste = await _personaService.ExistePaciente(request.PacienteId);
            if (!pacienteExiste)
                throw new Exception("Paciente no existe.");

            var medicoExiste = await _personaService.ExisteMedico(request.MedicoId);
            if (!medicoExiste)
                throw new Exception("Medico no existe.");

            var cita = new Cita(request.FechaHora, request.Lugar, request.PacienteId, request.MedicoId);

            _repository.Add(cita);
            _repository.Save();
            return cita.Id;
        }
    }
}
