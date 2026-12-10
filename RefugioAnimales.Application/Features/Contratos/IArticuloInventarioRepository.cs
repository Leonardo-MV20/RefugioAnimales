using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RefugioAnimal.Application.Features.ArticuloInventario;

namespace RefugioAnimal.Application.Features.ArticuloInventario.Contratos
{
    public interface IArticuloInventarioRepository
    {
        Task<IEnumerable<ArticuloInventarioDto>> GetAll();

        Task<ArticuloInventarioDto> GetById(Guid id);

        Task Insert(ArticuloInventarioRequest articulo);

        Task Update(ArticuloInventarioRequest articulo);

        Task Delete(Guid id);
    }
}