using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RefugioAnimal.Application.Features.Donacion;

namespace RefugioAnimal.Application.Features.Donacion.Contratos
{
    public interface IDonacionRepository
    {
        Task<IEnumerable<DonacionDto>> GetAll();

        Task<DonacionDto> GetById(Guid id);

        Task Insert(DonacionRequest donacion);

        Task Update(DonacionRequest donacion);

        Task Delete(Guid id);
    }
}