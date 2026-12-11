using FluentValidation;
using FluentValidation.Results;
using RefugioAnimal.Application.Features.ArticuloInventario.Contratos;
using RefugioAnimal.Application.Features.MovimientoInventario.Contratos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RefugioAnimal.Application.Features.MovimientoInventario
{
    public class MovimientoInventarioService
        : IMovimientoInventarioService
    {
        private readonly IMovimientoInventarioRepository _repository;

        private readonly IArticuloInventarioRepository _articuloRepository;

        private readonly IValidator<MovimientoInventarioRequest> _validator;

        public MovimientoInventarioService(
            IMovimientoInventarioRepository repository,
            IArticuloInventarioRepository articuloRepository,
            IValidator<MovimientoInventarioRequest> validator)
        {
            _repository = repository;
            _articuloRepository = articuloRepository;
            _validator = validator;
        }

        public async Task<IEnumerable<MovimientoInventarioDto>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<MovimientoInventarioDto> GetById(Guid id)
        {
            return await _repository.GetById(id);
        }

        public async Task<IEnumerable<MovimientoInventarioDto>> GetByArticuloId(
            Guid articuloId)
        {
            return await _repository.GetByArticuloId(articuloId);
        }

        public async Task<ValidationResult> Insert(
            MovimientoInventarioRequest movimiento)
        {
            var result = await _validator.ValidateAsync(movimiento);

            if (!result.IsValid)
            {
                return result;
            }

            if (movimiento.Fecha.Date > DateTime.Today)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "Fecha",
                        "La fecha del movimiento no puede ser futura."));

                return result;
            }

            if (movimiento.Cantidad <= 0)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "Cantidad",
                        "La cantidad debe ser mayor que cero."));

                return result;
            }

            if (decimal.Round(movimiento.Cantidad, 2) != movimiento.Cantidad)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "Cantidad",
                        "La cantidad no puede tener más de dos decimales."));

                return result;
            }

            var articulo =
                await _articuloRepository.GetById(
                    movimiento.ArticuloInventarioId);

            if (articulo == null)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "ArticuloInventarioId",
                        "El artículo seleccionado no existe."));

                return result;
            }

            if (!articulo.EstaActivo)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "ArticuloInventarioId",
                        "El artículo seleccionado está inactivo."));

                return result;
            }

            if (movimiento.TipoMovimiento == "Salida" &&
                movimiento.Cantidad > articulo.StockActual)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "Cantidad",
                        "No hay suficientes existencias para realizar la salida."));

                return result;
            }

            var registrado = await _repository.Insert(movimiento);

            if (!registrado)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "",
                        "No fue posible registrar el movimiento."));

                return result;
            }

            return result;
        }
    }
}