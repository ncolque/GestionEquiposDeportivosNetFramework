using System;

namespace WebApi.Models
{
    public class Jugador
    {
        public long IdJugador { get; set; }
        public string Nombre { get; set; }
        public int NivelHabilidad { get; set; }
        public string Posicion { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}