using System;

namespace RefugioAnimal.Application.Features.Donacion
{
    public class DonacionRequest
    {
        public Guid Id { get; set; }

        public Guid? AdoptanteId { get; set; }

        public DateTime Fecha { get; set; }

        public string Tipo { get; set; }

        public decimal? Monto { get; set; }

        public string Descripcion { get; set; }

        public string Observaciones { get; set; }
    }
}