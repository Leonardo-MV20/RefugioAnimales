using AutoMapper;
using RefugioAnimal.Application.Features.Adoptante;
using RefugioAnimal.Application.Features.HistorialCuidado;
using RefugioAnimal.Application.Features.Mascota;
using RefugioAnimal.Application.Features.SolicitudAdopcion;
using RefugioAnimal.Application.Features.Donacion;
using RefugioAnimal.Application.Features.ArticuloInventario;
using RefugioAnimal.Application.Features.MovimientoInventario;
using RefugioAnimal.Domain.Entities;

namespace RefugioAnimal.Application.Mappings
{
    public class ApplicationMappingProfile : Profile
    {
        public ApplicationMappingProfile()
        {
            CreateMap<Mascota, MascotaDto>();

            CreateMap<MascotaRequest, Mascota>()
                .ForMember(dest => dest.Id, src => src.Ignore())
                .ForMember(dest => dest.HistorialCuidados, src => src.Ignore())
                .ForMember(dest => dest.SolicitudesAdopcion, src => src.Ignore());

            CreateMap<HistorialCuidado, HistorialCuidadoDto>();

            CreateMap<HistorialCuidadoRequest, HistorialCuidado>()
                .ForMember(dest => dest.Id, src => src.Ignore())
                .ForMember(dest => dest.Mascota, src => src.Ignore());

            CreateMap<Adoptante, AdoptanteDto>();

            CreateMap<AdoptanteRequest, Adoptante>()
                .ForMember(dest => dest.Id, src => src.Ignore())
                .ForMember(dest => dest.SolicitudesAdopcion, src => src.Ignore());

            CreateMap<SolicitudAdopcion, SolicitudAdopcionDto>()
                .ForMember(
                    dest => dest.Adoptante,
                    opt => opt.MapFrom(src => src.Adoptante.NombreCompleto))
                .ForMember(
                    dest => dest.Mascota,
                    opt => opt.MapFrom(src => src.Mascota.Nombre));

            CreateMap<SolicitudAdopcionRequest, SolicitudAdopcion>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Adoptante, opt => opt.Ignore())
                .ForMember(dest => dest.Mascota, opt => opt.Ignore());

            CreateMap<Donacion, DonacionDto>()
                .ForMember(
                    dest => dest.Adoptante,
                    opt => opt.MapFrom(src => src.Adoptante != null
                        ? src.Adoptante.NombreCompleto
                        : "Sin adoptante registrado"));

            CreateMap<DonacionRequest, Donacion>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Adoptante, opt => opt.Ignore());

            CreateMap<ArticuloInventario, ArticuloInventarioDto>();

            CreateMap<ArticuloInventarioRequest, ArticuloInventario>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.StockActual, opt => opt.Ignore())
                .ForMember(dest => dest.MovimientosInventario, opt => opt.Ignore());

            CreateMap<MovimientoInventario, MovimientoInventarioDto>()
                .ForMember(
                    dest => dest.ArticuloInventario,
                    opt => opt.MapFrom(src => src.ArticuloInventario.Nombre))
                .ForMember(
                    dest => dest.UnidadMedida,
                    opt => opt.MapFrom(src => src.ArticuloInventario.UnidadMedida));

            CreateMap<MovimientoInventarioRequest, MovimientoInventario>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ArticuloInventario, opt => opt.Ignore());
        }
    }
}