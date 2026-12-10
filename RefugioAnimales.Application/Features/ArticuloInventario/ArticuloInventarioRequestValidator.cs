using FluentValidation;

namespace RefugioAnimal.Application.Features.ArticuloInventario
{
    public class ArticuloInventarioRequestValidator
        : AbstractValidator<ArticuloInventarioRequest>
    {
        public ArticuloInventarioRequestValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty()
                .WithMessage("El nombre es requerido.")
                .MaximumLength(150)
                .WithMessage("El nombre no puede superar los 150 caracteres.");

            RuleFor(x => x.Categoria)
                .NotEmpty()
                .WithMessage("La categoría es requerida.")
                .MaximumLength(80)
                .WithMessage("La categoría no puede superar los 80 caracteres.");

            RuleFor(x => x.UnidadMedida)
                .NotEmpty()
                .WithMessage("La unidad de medida es requerida.")
                .MaximumLength(30)
                .WithMessage("La unidad de medida no puede superar los 30 caracteres.");
        }
    }
}