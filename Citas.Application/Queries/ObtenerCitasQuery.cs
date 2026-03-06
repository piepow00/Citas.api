using Citas.Application.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Citas.Application.Queries
{
    public class ObtenerCitasQuery:IRequest<List<CitaDto>>
    {
    }
}
