using System;
using System.ComponentModel.DataAnnotations;

namespace RefugioAnimal.Web.ViewModels.ArticuloInventario
{
    public class ArticuloInventarioFormModelBase
    {
        [Required(ErrorMessage = "El nombre es requerido.")]
        [StringLength(150)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La categoría es requerida.")]
        [StringLength(80)]
        [Display(Name = "Categoría")]
        public string Categoria { get; set; }

        [Required(ErrorMessage = "La unidad de medida es requerida.")]
        [StringLength(30)]
        [Display(Name = "Unidad de medida")]
        public string UnidadMedida { get; set; }

        [Required(ErrorMessage = "El stock mínimo es requerido.")]
        [Display(Name = "Stock mínimo")]
        public decimal StockMinimo { get; set; }

        [Display(Name = "Está activo")]
        public bool EstaActivo { get; set; }
    }

    public class CrearArticuloInventarioFormModel
        : ArticuloInventarioFormModelBase
    {
    }

    public class EditarArticuloInventarioFormModel
        : ArticuloInventarioFormModelBase
    {
        public Guid Id { get; set; }
    }
}