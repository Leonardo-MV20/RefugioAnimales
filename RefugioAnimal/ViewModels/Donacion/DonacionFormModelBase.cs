using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace RefugioAnimal.Web.ViewModels.Donacion
{
    public class DonacionFormModelBase
    {
        [Display(Name = "Adoptante")]
        public Guid? AdoptanteId { get; set; }

        [Required(ErrorMessage = "La fecha es requerida.")]
        [Display(Name = "Fecha de donación")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El tipo de donación es requerido.")]
        [StringLength(30)]
        [Display(Name = "Tipo de donación")]
        public string Tipo { get; set; }

        [Display(Name = "Monto")]
        public decimal? Monto { get; set; }

        [StringLength(500)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [StringLength(500)]
        [Display(Name = "Observaciones")]
        public string Observaciones { get; set; }

        public IEnumerable<SelectListItem> AdoptanteOptions { get; set; }
    }

    public class CrearDonacionFormModel : DonacionFormModelBase
    {
    }

    public class EditarDonacionFormModel : DonacionFormModelBase
    {
        public Guid Id { get; set; }
    }
}