using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Citas.Domain.Contracts
{
    public interface IPersonaService
    {
        Task<bool> ExistePaciente(int pacienteId);
        Task<bool> ExisteMedico(int medicoId);
    }
}
