using System.Web.Mvc;
using Autofac;
using Autofac.Integration.Mvc;
using AutoMapper;
using FluentValidation;
using RefugioAnimal.Application.Features.Mascota;
using RefugioAnimal.Application.Features.Mascota.Contratos;
using RefugioAnimal.Application.Features.HistorialCuidado;
using RefugioAnimal.Application.Features.HistorialCuidado.Contratos;
using RefugioAnimal.Application.Features.Adoptante;
using RefugioAnimal.Application.Features.Adoptante.Contratos;
using RefugioAnimal.Application.Features.SolicitudAdopcion;
using RefugioAnimal.Application.Features.SolicitudAdopcion.Contratos;
using RefugioAnimal.Application.Features.Donacion;
using RefugioAnimal.Application.Features.Donacion.Contratos;
using RefugioAnimal.Application.Features.ArticuloInventario;
using RefugioAnimal.Application.Features.ArticuloInventario.Contratos;
using RefugioAnimal.Application.Features.MovimientoInventario;
using RefugioAnimal.Application.Features.MovimientoInventario.Contratos;
using RefugioAnimal.Infrastructure.Data;
using RefugioAnimal.Infrastructure.Persistence.Mascotas;
using RefugioAnimal.Infrastructure.Persistence.HistorialCuidados;
using RefugioAnimal.Infrastructure.Persistence.Adoptantes;
using RefugioAnimal.Infrastructure.Persistence.SolicitudesAdopcion;
using RefugioAnimal.Infrastructure.Persistence.Donacion;
using RefugioAnimal.Infrastructure.Persistence.ArticulosInventario;
using RefugioAnimal.Infrastructure.Persistence.MovimientosInventario;

namespace RefugioAnimal.Web.App_Start
{
    public static class ContainerConfig
    {
        public static void Register()
        {
            var builder = new ContainerBuilder();

            builder.RegisterControllers(typeof(MvcApplication).Assembly);

            builder.RegisterType<RefugioContext>()
                .InstancePerRequest();

            builder.RegisterInstance(AutoMapperConfig.Mapper)
                .As<IMapper>()
                .SingleInstance();

            builder.RegisterType<MascotaRepository>()
                .As<IMascotaRepository>()
                .InstancePerRequest();

            builder.RegisterType<MascotaService>()
                .As<IMascotaService>()
                .InstancePerRequest();

            builder.RegisterType<MascotaRequestValidator>()
                .As<IValidator<MascotaRequest>>()
                .InstancePerRequest();

            builder.RegisterType<HistorialCuidadoRepository>()
                .As<IHistorialCuidadoRepository>()
                .InstancePerRequest();

            builder.RegisterType<HistorialCuidadoService>()
                .As<IHistorialCuidadoService>()
                .InstancePerRequest();

            builder.RegisterType<HistorialCuidadoRequestValidator>()
                .InstancePerRequest();

            builder.RegisterType<AdoptanteRepository>()
                .As<IAdoptanteRepository>()
                .InstancePerRequest();

            builder.RegisterType<AdoptanteService>()
                .As<IAdoptanteService>()
                .InstancePerRequest();

            builder.RegisterType<AdoptanteRequestValidator>()
                .As<IValidator<AdoptanteRequest>>()
                .InstancePerRequest();

            builder.RegisterType<SolicitudAdopcionRepository>()
                .As<ISolicitudAdopcionRepository>()
                .InstancePerRequest();

            builder.RegisterType<SolicitudAdopcionService>()
                .As<ISolicitudAdopcionService>()
                .InstancePerRequest();

            builder.RegisterType<SolicitudAdopcionRequestValidator>()
                .As<IValidator<SolicitudAdopcionRequest>>()
                .InstancePerRequest();

            builder.RegisterType<DonacionRepository>()
                .As<IDonacionRepository>()
                .InstancePerRequest();

            builder.RegisterType<DonacionService>()
                .As<IDonacionService>()
                .InstancePerRequest();

            builder.RegisterType<DonacionRequestValidator>()
                .As<IValidator<DonacionRequest>>()
                .InstancePerRequest();

            builder.RegisterType<ArticuloInventarioRepository>()
                .As<IArticuloInventarioRepository>()
                .InstancePerRequest();

            builder.RegisterType<ArticuloInventarioService>()
                .As<IArticuloInventarioService>()
                .InstancePerRequest();

            builder.RegisterType<ArticuloInventarioRequestValidator>()
                .As<IValidator<ArticuloInventarioRequest>>()
                .InstancePerRequest();

            builder.RegisterType<MovimientoInventarioRepository>()
                .As<IMovimientoInventarioRepository>()
                .InstancePerRequest();

            builder.RegisterType<MovimientoInventarioService>()
                .As<IMovimientoInventarioService>()
                .InstancePerRequest();

            builder.RegisterType<MovimientoInventarioRequestValidator>()
                .As<IValidator<MovimientoInventarioRequest>>()
                .InstancePerRequest();

            var container = builder.Build();

            DependencyResolver.SetResolver(
                new AutofacDependencyResolver(container));
        }
    }
}