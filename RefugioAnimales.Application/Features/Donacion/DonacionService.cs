using FluentValidation;
using FluentValidation.Results;
using RefugioAnimal.Application.Features.Adoptante.Contratos;
using RefugioAnimal.Application.Features.Donacion.Contratos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RefugioAnimal.Application.Features.Donacion
{
    public class DonacionService : IDonacionService
    {
        private readonly IDonacionRepository _repository;
        private readonly IAdoptanteRepository _adoptanteRepository;
        private readonly IValidator<DonacionRequest> _validator;

        public DonacionService(
            IDonacionRepository repository,
            IAdoptanteRepository adoptanteRepository,
            IValidator<DonacionRequest> validator)
        {
            _repository = repository;
            _adoptanteRepository = adoptanteRepository;
            _validator = validator;
        }

        public async Task<ValidationResult> Delete(Guid id)
        {
            var donacion = await GetById(id);

            if (donacion == null)
            {
                var validationResult = new ValidationResult();

                validationResult.Errors.Add(
                    new ValidationFailure(
                        "Id",
                        "La donación no existe."));

                return validationResult;
            }

            await _repository.Delete(id);

            return new ValidationResult();
        }

        public async Task<IEnumerable<DonacionDto>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<DonacionDto> GetById(Guid id)
        {
            return await _repository.GetById(id);
        }

        public async Task<ValidationResult> Insert(
            DonacionRequest donacion)
            => await Save(donacion, false);

        public async Task<ValidationResult> Update(
            DonacionRequest donacion)
            => await Save(donacion, true);

        private async Task<ValidationResult> Save(
            DonacionRequest donacion,
            bool isUpdate)
        {
            var result = await _validator.ValidateAsync(donacion);

            if (!result.IsValid)
            {
                return result;
            }

            if (donacion.Fecha.Date > DateTime.Today)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "Fecha",
                        "La fecha de la donación no puede ser futura."));

                return result;
            }

            if (donacion.AdoptanteId.HasValue)
            {
                var adoptante =
                    await _adoptanteRepository.GetById(
                        donacion.AdoptanteId.Value);

                if (adoptante == null)
                {
                    result.Errors.Add(
                        new ValidationFailure(
                            "AdoptanteId",
                            "El adoptante seleccionado no existe."));

                    return result;
                }
            }

            if (donacion.Tipo == "Monetaria")
            {
                if (!donacion.Monto.HasValue ||
                    donacion.Monto.Value <= 0)
                {
                    result.Errors.Add(
                        new ValidationFailure(
                            "Monto",
                            "El monto debe ser mayor que cero."));

                    return result;
                }
            }

            if (donacion.Tipo == "En especie")
            {
                if (string.IsNullOrWhiteSpace(donacion.Descripcion))
                {
                    result.Errors.Add(
                        new ValidationFailure(
                            "Descripcion",
                            "Debe indicar los artículos donados."));

                    return result;
                }

                donacion.Monto = null;
            }

            if (isUpdate &&
                await _repository.GetById(donacion.Id) == null)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "Id",
                        "La donación que intenta actualizar no existe."));

                return result;
            }

            await (
                isUpdate
                    ? _repository.Update(donacion)
                    : _repository.Insert(donacion)
            );

            return result;
        }
    }
}