using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RefugioAnimal.Application.Features.ArticuloInventario;

namespace RefugioAnimal.Application.Features.ArticuloInventario.Contratos
{
    public interface IArticuloInventarioService
    {
        Task<IEnumerable<ArticuloInventarioDto>> GetAll();

        Task<ArticuloInventarioDto> GetById(Guid id);

        Task<ValidationResult> Insert(
            ArticuloInventarioRequest articulo);

        Task<ValidationResult> Update(
            ArticuloInventarioRequest articulo);

        Task<ValidationResult> Delete(Guid id);
    }
}