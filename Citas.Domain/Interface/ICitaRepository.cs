using Citas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Citas.Domain.Interface
{
    public interface ICitaRepository
    {
        void Add(Cita cita);
        Task<Cita> GetById(int id);
        Task<IEnumerable<Cita>> GetAll();
        Task Update(Cita cita);
        void Save();
        void Delete(int id);
    }
}
