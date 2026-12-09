using System;
using System.ComponentModel.DataAnnotations;

namespace RefugioAnimal.Domain.Entities
{
    public class Donacion
    {
        public Guid Id { get; set; }

        public Guid? AdoptanteId { get; set; }

        public DateTime Fecha { get; set; }

        [Required]
        [StringLength(30)]
        public string Tipo { get; set; }

        public decimal? Monto { get; set; }

        [StringLength(500)]
        public string Descripcion { get; set; }

        [StringLength(500)]
        public string Observaciones { get; set; }

        public virtual Adoptante Adoptante { get; set; }
    }
}