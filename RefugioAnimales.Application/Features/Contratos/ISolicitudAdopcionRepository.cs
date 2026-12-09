using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RefugioAnimal.Application.Features.SolicitudAdopcion.Contratos
{
    public interface ISolicitudAdopcionRepository
    {
        Task<IEnumerable<SolicitudAdopcionDto>> GetAll();

        Task<SolicitudAdopcionDto> GetById(Guid id);

        Task<IEnumerable<SolicitudAdopcionDto>> GetByAdoptanteId(Guid adoptanteId);

        Task Insert(SolicitudAdopcionRequest solicitud);

        Task Update(SolicitudAdopcionRequest solicitud);

        Task Delete(Guid id);

        Task<bool> Aprobar(Guid id);

        Task<bool> Rechazar(Guid id);
    }
}