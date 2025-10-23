using System;

namespace CinemaApi.Models
{
    public class Biglietto
    {
        public Guid Id { get; set; }
        public DateTime OrarioAcquisto { get; set; }
        public int Fila { get; set; }
        public int Numero { get; set; }
        public decimal Costo { get; set; }

        // Relazione
        public Guid ProiezioneId { get; set; }
        public Proiezione Proiezione { get; set; }
    }
}
