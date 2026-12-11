using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RefugioAnimal.Application.Features.MovimientoInventario;

namespace RefugioAnimal.Application.Features.MovimientoInventario.Contratos
{
    public interface IMovimientoInventarioRepository
    {
        Task<IEnumerable<MovimientoInventarioDto>> GetAll();

        Task<MovimientoInventarioDto> GetById(Guid id);

        Task<IEnumerable<MovimientoInventarioDto>> GetByArticuloId(
            Guid articuloId);

        Task<bool> Insert(
            MovimientoInventarioRequest movimiento);
    }
}