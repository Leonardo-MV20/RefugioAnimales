using System;
using FluentValidation;

namespace RefugioAnimal.Application.Features.HistorialCuidado
{
    public class HistorialCuidadoRequestValidator : AbstractValidator<HistorialCuidadoRequest>
    {
        public HistorialCuidadoRequestValidator()
        {
            RuleFor(x => x.MascotaId)
                .NotEqual(Guid.Empty)
                .WithMessage("Debe seleccionar una mascota.");

            RuleFor(x => x.Fecha)
                .NotEmpty()
                .WithMessage("La fecha del cuidado es obligatoria.")
                .Must(fecha => fecha.Date <= DateTime.Today)
                .WithMessage("La fecha del cuidado no puede ser futura.");

            RuleFor(x => x.Tipo)
                .NotEmpty()
                .WithMessage("El tipo de cuidado es obligatorio.")
                .MaximumLength(50)
                .WithMessage("El tipo de cuidado admite hasta 50 caracteres.");

            RuleFor(x => x.Descripcion)
                .NotEmpty()
                .WithMessage("La descripción es obligatoria.")
                .MaximumLength(500)
                .WithMessage("La descripción admite hasta 500 caracteres.");

            RuleFor(x => x.Responsable)
                .MaximumLength(150)
                .WithMessage("El responsable admite hasta 150 caracteres.");

            RuleFor(x => x.ProximaRevision)
                .Must((request, fecha) =>
                    !fecha.HasValue ||
                    fecha.Value.Date > request.Fecha.Date)
                .WithMessage("La próxima revisión debe ser posterior a la fecha del cuidado.")
                .Must(fecha =>
                    !fecha.HasValue ||
                    fecha.Value.Date >= DateTime.Today)
                .WithMessage("La próxima revisión no puede ser una fecha pasada.");
        }
    }
}