using System;
using System.ComponentModel.DataAnnotations;

namespace RefugioAnimal.Web.ViewModels.SolicitudAdopcion
{
    public class SolicitarAdopcionFormModel
    {
        public Guid MascotaId { get; set; }

        public string MascotaNombre { get; set; }

        [Required(ErrorMessage = "El motivo es obligatorio.")]
        [StringLength(500, ErrorMessage = "El motivo no puede superar los 500 caracteres.")]
        [Display(Name = "Motivo de adopción")]
        public string Motivo { get; set; }
    }
}