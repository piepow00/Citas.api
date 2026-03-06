using Citas.Application.Commands;
using Citas.Application.Dtos;
using Citas.Application.Handlers;
using Citas.Application.Queries;
using Citas.Domain.Contracts;
using Citas.Domain.Interface;
using Citas.Infrastructure.Context;
using Citas.Infrastructure.Messaging;
using Citas.Infrastructure.Repository;
using Citas.Infrastructure.Service;
using MediatR;
using System.Collections.Generic;
using System.Web.Http;
using Unity;
using Unity.Lifetime;
using Unity.WebApi;

namespace Citas.api
{
    public static class UnityConfig
    {
        public static void Register(HttpConfiguration config)
        {
            var container = new UnityContainer();

            #region DbContext
            container.RegisterType<CitasDbContext>(
                new HierarchicalLifetimeManager());
            #endregion
            #region Repository
            container.RegisterType<ICitaRepository, CitaRepository>(
                new HierarchicalLifetimeManager());
            container.RegisterType<IPersonaService, PersonaService>(
                new HierarchicalLifetimeManager());
            container.RegisterType<RabbitPublisher>(
                new HierarchicalLifetimeManager());
            #endregion

            #region Handler
            container.RegisterType<
                IRequestHandler<CrearCitaCommand, int>,
                CrearCitaCommandHandler>();

            container.RegisterType<
                IRequestHandler<ObtenerCitasQuery, List<CitaDto>>,
                ObtenerCitasQueryHandler>();

            container.RegisterType<
                IRequestHandler<EliminarCitaCommand, string>,
                EliminarCitaHandler>();

            container.RegisterType<
               IRequestHandler<ActualizarEstadoCommand, bool>,
               ActualizarEstadoHandler>();

            //container.RegisterType<
            //    IRequestHandler<ObtenerPersonaPorIdQuery, PersonaDto>,
            //    ObtenerPersonaPorIdQueryHandler>();

            //container.RegisterType<
            //    IRequestHandler<ObtenerPersonasQuery, List<PersonaDto>>,
            //    ObtenerPersonasQueryHandler>();

            #endregion

            #region MediatR
            container.RegisterType<IMediator, Mediator>();
            #endregion

            container.RegisterFactory<ServiceFactory>(c =>
                new ServiceFactory(t => c.Resolve(t)));

            config.DependencyResolver =
                new UnityDependencyResolver(container);
        }
    }
}