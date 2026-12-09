using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RefugioAnimal.Application.Features.Donacion;

namespace RefugioAnimal.Application.Features.Donacion.Contratos
{
    public interface IDonacionService
    {
        Task<IEnumerable<DonacionDto>> GetAll();

        Task<DonacionDto> GetById(Guid id);

        Task<ValidationResult> Insert(DonacionRequest donacion);

        Task<ValidationResult> Update(DonacionRequest donacion);

        Task<ValidationResult> Delete(Guid id);
    }
}