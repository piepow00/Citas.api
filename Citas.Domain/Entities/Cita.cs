using Citas.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Citas.Domain.Entities
{
    public class Cita
    {
        public int Id { get; private set; }
        public DateTime Fecha { get; private set; }
        public string Lugar { get; private set; }

        public int PacienteId { get; private set; }
        public int MedicoId { get; private set; }

        public EstadoCita Estado { get; private set; }

        protected Cita() { }

        public Cita(DateTime fecha, string lugar, int pacienteId, int medicoId)
        {
            Fecha = fecha;
            Lugar = lugar;
            PacienteId = pacienteId;
            MedicoId = medicoId;
            Estado = EstadoCita.Pendiente;
        }

        public static Cita Crear(DateTime fecha, string lugar, int pacienteId, int medicoId)
        {
            Cita result = new Cita(fecha, lugar, pacienteId, medicoId);
            return result;
        }
        public void Iniciar()
        {
            if (Estado != EstadoCita.Pendiente)
                throw new InvalidOperationException("Solo citas pendientes pueden iniciar.");

            Estado = EstadoCita.EnProceso;
        }

        public void Finalizar()
        {
            if (Estado != EstadoCita.EnProceso)
                throw new InvalidOperationException("Solo citas en proceso pueden finalizar.");

            Estado = EstadoCita.Finalizada;
        }

        public void Cancelar()
        {
            if (Estado == EstadoCita.Finalizada)
                throw new InvalidOperationException("No se puede cancelar una cita finalizada.");

            Estado = EstadoCita.Cancelada;
        }

        public void ActualizarLugar(string nuevoLugar)
        {
            Lugar = nuevoLugar;
        }
    }
}
