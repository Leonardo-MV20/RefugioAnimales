using System;

namespace RefugioAnimal.Web.ViewModels.ArticuloInventario
{
    public class ArticuloInventarioViewModel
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