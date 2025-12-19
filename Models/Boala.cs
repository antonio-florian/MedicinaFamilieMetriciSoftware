using System.Collections.Generic;

namespace MedicinaFamilieMetrici.Models
{
    public class Boala
    {
        public int Id { get; set; }
        public string Nume { get; set; } = string.Empty;

        // Many-to-many navigation
        public List<Pacient> Pacienti { get; set; } = new();
    }
}