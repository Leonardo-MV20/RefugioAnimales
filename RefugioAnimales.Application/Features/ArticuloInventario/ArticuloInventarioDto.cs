using System;

namespace RefugioAnimal.Application.Features.ArticuloInventario
{
    public class ArticuloInventarioDto
    {
        public Guid Id { get; set; }

        public string Nombre { get; set; }

        public string Categoria { get; set; }

        public string UnidadMedida { get; set; }

        public decimal StockActual { get; set; }

        public decimal StockMinimo { get; set; }

        public bool EstaActivo { get; set; }
    }
}