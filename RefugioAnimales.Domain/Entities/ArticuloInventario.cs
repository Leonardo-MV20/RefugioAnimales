using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RefugioAnimal.Domain.Entities
{
    public class ArticuloInventario
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(80)]
        public string Categoria { get; set; }

        [Required]
        [StringLength(30)]
        public string UnidadMedida { get; set; }

        public decimal StockActual { get; set; }

        public decimal StockMinimo { get; set; }

        public bool EstaActivo { get; set; }

        public virtual ICollection<MovimientoInventario> MovimientosInventario { get; set; }
    }
}