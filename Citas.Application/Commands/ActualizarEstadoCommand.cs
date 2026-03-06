using Citas.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Citas.Application.Commands
{
    public class ActualizarEstadoCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public EstadoCita NuevoEstado { get; set; }
    }
}
