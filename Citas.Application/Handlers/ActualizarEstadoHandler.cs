using Citas.Application.Commands;
using Citas.Domain.Entities;
using Citas.Domain.Enums;
using Citas.Domain.Events;
using Citas.Domain.Interface;
using Citas.Infrastructure.Messaging;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Citas.Application.Handlers
{
    public class ActualizarEstadoHandler : IRequestHandler<ActualizarEstadoCommand, bool>
    {
        private readonly ICitaRepository _repository;
        private readonly RabbitPublisher _publisher;

        public ActualizarEstadoHandler(ICitaRepository repository, RabbitPublisher rabbitPublisher)
        {
            _repository = repository;
            _publisher = rabbitPublisher;
        }

        public async Task<bool> Handle(
            ActualizarEstadoCommand request,
            CancellationToken cancellationToken)
        {
            Cita cita = await _repository.GetById(request.Id);

            if (cita == null)
                return false;

            switch (request.NuevoEstado)
            {
                case EstadoCita.EnProceso:
                    cita.Iniciar();
                    break;
                case EstadoCita.Finalizada:
                    cita.Finalizar();
                    var evento = new CitaFinalizadaEvent
                    {
                        CitaId = cita.Id,
                        PacienteId = cita.PacienteId,
                        MedicoId = cita.MedicoId
                    };

                    _publisher.PublicarCitaFinalizada(evento);
                    break;
                case EstadoCita.Cancelada:
                    cita.Cancelar();
                    break;
                default:
                    throw new InvalidOperationException("Estado no válido");
            }


            await _repository.Update(cita);

            return true;
        }
    }
}
