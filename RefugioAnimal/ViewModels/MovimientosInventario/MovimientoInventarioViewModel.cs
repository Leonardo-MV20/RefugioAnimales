using System;

namespace RefugioAnimal.Web.ViewModels.MovimientoInventario
{
    public class MovimientoInventarioViewModel
    {
        public Guid Id { get; set; }

        public Guid ArticuloInventarioId { get; set; }

        public DateTime Fecha { get; set; }

        public string TipoMovimiento { get; set; }

        public decimal Cantidad { get; set; }

        public string Motivo { get; set; }

        public string Observaciones { get; set; }

        public string ArticuloInventario { get; set; }

        public string UnidadMedida { get; set; }
    }
}