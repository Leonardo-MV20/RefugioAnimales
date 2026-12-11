using FluentValidation;

namespace RefugioAnimal.Application.Features.MovimientoInventario
{
    public class MovimientoInventarioRequestValidator
        : AbstractValidator<MovimientoInventarioRequest>
    {
        public MovimientoInventarioRequestValidator()
        {
            RuleFor(x => x.ArticuloInventarioId)
                .NotEmpty()
                .WithMessage("Debe seleccionar un artículo.");

            RuleFor(x => x.Fecha)
                .NotEmpty()
                .WithMessage("La fecha es requerida.");

            RuleFor(x => x.TipoMovimiento)
                .NotEmpty()
                .WithMessage("El tipo de movimiento es requerido.")
                .MaximumLength(30)
                .WithMessage("El tipo no puede superar los 30 caracteres.")
                .Must(tipo => tipo == "Entrada" ||
                              tipo == "Salida")
                .WithMessage("Debe seleccionar un tipo de movimiento válido.");

            RuleFor(x => x.Motivo)
                .MaximumLength(250)
                .WithMessage("El motivo no puede superar los 250 caracteres.");

            RuleFor(x => x.Observaciones)
                .MaximumLength(500)
                .WithMessage("Las observaciones no pueden superar los 500 caracteres.");
        }
    }
}