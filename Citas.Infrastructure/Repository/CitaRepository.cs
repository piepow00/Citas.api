using Citas.Domain.Entities;
using Citas.Domain.Interface;
using Citas.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Citas.Infrastructure.Repository
{
    public class CitaRepository : ICitaRepository
    {
        private readonly CitasDbContext _context;

        public CitaRepository(CitasDbContext context)
        {
            _context = context;
        }
        public void Add(Cita cita)
        {
            _context.Citas.Add(cita);
        }

        public async Task<IEnumerable<Cita>> GetAll()
        {
            return await _context.Citas.ToListAsync();
        }

        public async Task<Cita> GetById(int id)
        {
            return await _context.Citas.FindAsync(id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public async Task Update(Cita cita)
        {
            _context.Entry(cita).State = System.Data.Entity.EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public void Delete(int id)
        {
            var persona = _context.Citas.Find(id);
            if (persona != null)
                _context.Citas.Remove(persona);
            _context.SaveChanges();
        }
    }
}
