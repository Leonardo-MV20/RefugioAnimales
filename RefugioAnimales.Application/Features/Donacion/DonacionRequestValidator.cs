using FluentValidation;

namespace RefugioAnimal.Application.Features.Donacion
{
    public class DonacionRequestValidator
        : AbstractValidator<DonacionRequest>
    {
        public DonacionRequestValidator()
        {
            RuleFor(x => x.Fecha)
                .NotEmpty()
                .WithMessage("La fecha es requerida.");

            RuleFor(x => x.Tipo)
                .NotEmpty()
                .WithMessage("El tipo de donación es requerido.")
                .MaximumLength(30)
                .WithMessage("El tipo no puede superar los 30 caracteres.")
                .Must(tipo => tipo == "Monetaria" ||
                              tipo == "En especie")
                .WithMessage("Debe seleccionar un tipo de donación válido.");

            RuleFor(x => x.Descripcion)
                .MaximumLength(500)
                .WithMessage("La descripción no puede superar los 500 caracteres.");

            RuleFor(x => x.Observaciones)
                .MaximumLength(500)
                .WithMessage("Las observaciones no pueden superar los 500 caracteres.");
        }
    }
}