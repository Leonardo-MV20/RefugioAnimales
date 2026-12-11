using AutoMapper;
using RefugioAnimal.Application.Features.Adoptante;
using RefugioAnimal.Application.Features.ArticuloInventario;
using RefugioAnimal.Application.Features.Donacion;
using RefugioAnimal.Application.Features.HistorialCuidado;
using RefugioAnimal.Application.Features.Mascota;
using RefugioAnimal.Application.Features.MovimientoInventario;
using RefugioAnimal.Application.Features.SolicitudAdopcion;
using RefugioAnimal.Web.ViewModels.MovimientoInventario;
using RefugioAnimal.Web.ViewModels.Adoptante;
using RefugioAnimal.Web.ViewModels.ArticuloInventario;
using RefugioAnimal.Web.ViewModels.Donacion;
using RefugioAnimal.Web.ViewModels.HistorialCuidado;
using RefugioAnimal.Web.ViewModels.Mascota;
using RefugioAnimal.Web.ViewModels.SolicitudAdopcion;

namespace RefugioAnimal.Web.Mappings
{
    public class WebMappingProfile : Profile
    {
        public WebMappingProfile()
        {
            CreateMap<MascotaDto, MascotaViewModel>();

            CreateMap<MascotaDto, EditarMascotaFormModel>();

            CreateMap<EditarMascotaFormModel, MascotaRequest>();

            CreateMap<CrearMascotaFormModel, MascotaRequest>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<HistorialCuidadoDto, HistorialCuidadoViewModel>();

            CreateMap<CrearHistorialCuidadoFormModel, HistorialCuidadoRequest>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<EditarHistorialCuidadoFormModel, HistorialCuidadoRequest>();

            CreateMap<HistorialCuidadoDto, EditarHistorialCuidadoFormModel>();

            CreateMap<AdoptanteDto, AdoptanteViewModel>();

            CreateMap<AdoptanteDto, EditarAdoptanteFormModel>();

            CreateMap<EditarAdoptanteFormModel, AdoptanteRequest>()
                .ForMember(dest => dest.ApplicationUserId, opt => opt.Ignore());

            CreateMap<CrearAdoptanteFormModel, AdoptanteRequest>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ApplicationUserId, opt => opt.Ignore());

            CreateMap<SolicitudAdopcionDto, SolicitudAdopcionViewModel>();

            CreateMap<SolicitudAdopcionDto, EditarSolicitudAdopcionFormModel>()
                .ForMember(dest => dest.AdoptanteOptions, opt => opt.Ignore())
                .ForMember(dest => dest.MascotaOptions, opt => opt.Ignore());

            CreateMap<EditarSolicitudAdopcionFormModel, SolicitudAdopcionRequest>();

            CreateMap<CrearSolicitudAdopcionFormModel, SolicitudAdopcionRequest>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<SolicitarAdopcionFormModel, SolicitudAdopcionRequest>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.AdoptanteId, opt => opt.Ignore())
                .ForMember(dest => dest.FechaSolicitud, opt => opt.Ignore())
                .ForMember(dest => dest.Estado, opt => opt.Ignore());

            CreateMap<DonacionDto, DonacionViewModel>();

            CreateMap<DonacionDto, EditarDonacionFormModel>()
                .ForMember(dest => dest.AdoptanteOptions, opt => opt.Ignore());

            CreateMap<EditarDonacionFormModel, DonacionRequest>();

            CreateMap<CrearDonacionFormModel, DonacionRequest>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<ArticuloInventarioDto, ArticuloInventarioViewModel>();

            CreateMap<ArticuloInventarioDto, EditarArticuloInventarioFormModel>();

            CreateMap<EditarArticuloInventarioFormModel, ArticuloInventarioRequest>();

            CreateMap<CrearArticuloInventarioFormModel, ArticuloInventarioRequest>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<MovimientoInventarioDto, MovimientoInventarioViewModel>();

            CreateMap<MovimientoInventarioFormModel, MovimientoInventarioRequest>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}