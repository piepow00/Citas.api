using Citas.Application.Commands;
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
    public class EliminarCitaHandler : IRequestHandler<EliminarCitaCommand, string>
    {
        private readonly ICitaRepository _repository;

        public EliminarCitaHandler(ICitaRepository repository)
        {
            _repository = repository;
        }

        public Task<string> Handle(EliminarCitaCommand request, CancellationToken cancellationToken)
        {
            _repository.Delete(request.Id);
            _repository.Save();

            return Task.FromResult("Registro Eliminado");
        }
    }
}
