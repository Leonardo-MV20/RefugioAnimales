using System;
using System.ComponentModel.DataAnnotations;

namespace RefugioAnimal.Domain.Entities
{
    public class MovimientoInventario
    {
        public Guid Id { get; set; }

        public Guid ArticuloInventarioId { get; set; }

        public DateTime Fecha { get; set; }

        [Required]
        [StringLength(30)]
        public string TipoMovimiento { get; set; }

        public decimal Cantidad { get; set; }

        [StringLength(250)]
        public string Motivo { get; set; }

        [StringLength(500)]
        public string Observaciones { get; set; }

        public virtual ArticuloInventario ArticuloInventario { get; set; }
    }
}