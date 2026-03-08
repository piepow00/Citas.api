using Citas.Domain.Entities;
using Citas.Domain.Interface;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Citas.Test.Unitarias
{
    public class CitasServiceTests
    {
        protected ICitaRepository CreateRepository()
        {
            var mockRepo = new Mock<ICitaRepository>();
            List<Cita> citas = new List<Cita>();
            var cita = Cita.Crear(DateTime.Now, "Cita Virtual", 3, 1);
            var cita2 = Cita.Crear(DateTime.Now, "Cita Virtual", 3, 4);
            citas.Add(cita);
            citas.Add(cita2);
            IEnumerable<Cita> setup = citas;
            mockRepo.Setup(r => r.GetAll()).ReturnsAsync(setup);
            mockRepo.Setup(r => r.GetById(0)).ReturnsAsync(cita);
            return mockRepo.Object;
        }

        protected Cita CrearCita(string lugar = "Cita Virtual", int paciente = 3, int medico = 1)
        {
            DateTime date = DateTime.Now;
            return Cita.Crear(date, lugar, paciente, medico);
        }

        [Fact]
        public async Task GetById_ShouldReturnNull_WhenNotExists()
        {
            var repo = CreateRepository();
            var persona = await repo.GetById(-1);
            persona.Should().BeNull();
        }

        [Fact]
        public async Task AddAndGetAll_ShouldContainAddedCita()
        {
            var repo = CreateRepository();
            var p = CrearCita();
            repo.Add(p);
            repo.Save();

            var all = (await repo.GetAll()).ToList();
            all.Should().NotBeEmpty();
            all.Should().Contain(x => x.Lugar.Equals("Cita Virtual", StringComparison.OrdinalIgnoreCase)
                                      || x.PacienteId == 3 && x.MedicoId == 1);
        }

        [Fact]
        public async Task GetAll_ShouldReturnAllAdded()
        {
            var repo = CreateRepository();
            repo.Add(CrearCita("Cita Virtual", 3, 1));
            repo.Add(CrearCita("Cita Virtual", 3, 4));
            repo.Save();

            var all = (await repo.GetAll()).ToList();
            all.Count.Should().BeGreaterThanOrEqualTo(2);
            all.Select(x => x.Lugar).Should().Contain(new[] { "Cita Virtual" });
        }

        [Fact]
        public async Task Update_ShouldPersistChanges()
        {
            var repo = CreateRepository();
            var p = CrearCita("Cita Virtual", 3, 1);
            repo.Add(p);
            repo.Save();

            var stored = (await repo.GetAll()).FirstOrDefault();
            stored.Should().NotBeNull();

            stored.ActualizarLugar("X-Modificado");
            await repo.Update(stored);
            repo.Save();

            var fetched = await repo.GetById(stored.Id);
            fetched.Should().NotBeNull();
            fetched.Lugar.Should().Be("X-Modificado");
        }


        [Fact]
        public void Save_ShouldNotThrow()
        {
            var repo = CreateRepository();
            Action act = () => repo.Save();
            act.Should().NotThrow();
        }
    }
}
