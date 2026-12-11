using FluentValidation;
using FluentValidation.Results;
using RefugioAnimal.Application.Features.ArticuloInventario.Contratos;
using RefugioAnimal.Application.Features.MovimientoInventario.Contratos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RefugioAnimal.Application.Features.ArticuloInventario
{
    public class ArticuloInventarioService : IArticuloInventarioService
    {
        private readonly IArticuloInventarioRepository _repository;
        private readonly IMovimientoInventarioRepository _movimientoRepository;
        private readonly IValidator<ArticuloInventarioRequest> _validator;

        public ArticuloInventarioService(
            IArticuloInventarioRepository repository,
            IMovimientoInventarioRepository movimientoRepository,
            IValidator<ArticuloInventarioRequest> validator)
        {
            _repository = repository;
            _movimientoRepository = movimientoRepository;
            _validator = validator;
        }

        public async Task<ValidationResult> Delete(Guid id)
        {
            var articulo = await GetById(id);

            if (articulo == null)
            {
                var validationResult = new ValidationResult();

                validationResult.Errors.Add(
                    new ValidationFailure(
                        "Id",
                        "El artículo no existe."));

                return validationResult;
            }

            if (articulo.StockActual > 0)
            {
                var validationResult = new ValidationResult();

                validationResult.Errors.Add(
                    new ValidationFailure(
                        "",
                        "No se puede eliminar un artículo que tiene existencias."));

                return validationResult;
            }

            var movimientos =
                await _movimientoRepository.GetByArticuloId(id);

            if (movimientos.Any())
            {
                var validationResult = new ValidationResult();

                validationResult.Errors.Add(
                    new ValidationFailure(
                        "",
                        "No se puede eliminar un artículo que tiene movimientos registrados."));

                return validationResult;
            }

            await _repository.Delete(id);

            return new ValidationResult();
        }

        public async Task<IEnumerable<ArticuloInventarioDto>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<ArticuloInventarioDto> GetById(Guid id)
        {
            return await _repository.GetById(id);
        }

        public async Task<ValidationResult> Insert(
            ArticuloInventarioRequest articulo)
            => await Save(articulo, false);

        public async Task<ValidationResult> Update(
            ArticuloInventarioRequest articulo)
            => await Save(articulo, true);

        private async Task<ValidationResult> Save(
            ArticuloInventarioRequest articulo,
            bool isUpdate)
        {
            var result = await _validator.ValidateAsync(articulo);

            if (!result.IsValid)
            {
                return result;
            }

            if (articulo.StockMinimo < 0)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "StockMinimo",
                        "El stock mínimo no puede ser negativo."));

                return result;
            }

            if (isUpdate)
            {
                var articuloExistente =
                    await _repository.GetById(articulo.Id);

                if (articuloExistente == null)
                {
                    result.Errors.Add(
                        new ValidationFailure(
                            "Id",
                            "El artículo que intenta actualizar no existe."));

                    return result;
                }

                if (articulo.UnidadMedida != articuloExistente.UnidadMedida)
                {
                    var movimientos =
                        await _movimientoRepository.GetByArticuloId(articulo.Id);

                    if (movimientos.Any())
                    {
                        result.Errors.Add(
                            new ValidationFailure(
                                "UnidadMedida",
                                "No se puede cambiar la unidad de medida de un artículo que tiene movimientos registrados."));

                        return result;
                    }
                }
            }

            await (
                isUpdate
                    ? _repository.Update(articulo)
                    : _repository.Insert(articulo)
            );

            return result;
        }
    }
}