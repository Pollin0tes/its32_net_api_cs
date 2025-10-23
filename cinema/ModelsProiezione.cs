using System;

namespace CinemaApi.Models
{
    public class Proiezione
    {
        public Guid Id { get; set; }
        public string Titolo { get; set; }
        public int Durata { get; set; }
        public string Genere { get; set; }
        public string Nazionalita { get; set; }
        public string Lingua { get; set; }
        public string Descrizione { get; set; }
        public string Sala { get; set; }
        public DateTime OrarioInizio { get; set; }
        public string PosterUrl { get; set; } // URL immagine film

    }
}
