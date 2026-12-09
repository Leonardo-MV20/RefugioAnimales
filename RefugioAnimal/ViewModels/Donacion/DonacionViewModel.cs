using System;

namespace RefugioAnimal.Web.ViewModels.Donacion
{
    public class DonacionViewModel
    {
        public Guid Id { get; set; }

        public Guid? AdoptanteId { get; set; }

        public DateTime Fecha { get; set; }

        public string Tipo { get; set; }

        public decimal? Monto { get; set; }

        public string Descripcion { get; set; }

        public string Observaciones { get; set; }

        public string Adoptante { get; set; }
    }
}