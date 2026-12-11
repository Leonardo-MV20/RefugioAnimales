using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace RefugioAnimal.Web.ViewModels.MovimientoInventario
{
    public class MovimientoInventarioFormModel
    {
        [Required(ErrorMessage = "Debe seleccionar un artículo.")]
        [Display(Name = "Artículo")]
        public Guid ArticuloInventarioId { get; set; }

        [Required(ErrorMessage = "La fecha es requerida.")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El tipo de movimiento es requerido.")]
        [StringLength(30)]
        [Display(Name = "Tipo de movimiento")]
        public string TipoMovimiento { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida.")]
        public decimal Cantidad { get; set; }

        [StringLength(250)]
        public string Motivo { get; set; }

        [StringLength(500)]
        public string Observaciones { get; set; }

        public IEnumerable<SelectListItem> ArticuloOptions { get; set; }
    }
}