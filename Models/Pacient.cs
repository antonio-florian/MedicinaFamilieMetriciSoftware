using System.Collections.Generic;

namespace MedicinaFamilieMetrici.Models
{
    public class Pacient
    {
        public int Id { get; set; }
        public string Nume { get; set; } = string.Empty;
        public int Varsta { get; set; }
        public string DomeniuActivitate { get; set; } = string.Empty;

        public List<Reteta> Retete { get; set; } = new();
        // Many-to-many navigation
        public List<Boala> Boli { get; set; } = new();
    }
}