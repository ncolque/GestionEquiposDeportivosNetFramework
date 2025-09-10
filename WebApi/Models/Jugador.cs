using System;

namespace WebApi.Models
{
    public class Jugador
    {
        public long Id { get; set; }
        public string Nombre { get; set; }
        public int NivelHabilidad { get; set; }
        public string Posicion { get; set; }
        public DateTime Cumpleano { get; set; }
    }
}