namespace MedicinaFamilieMetrici.Models
{
    public class Reteta
    {
        public int Id { get; set; }
        public int PacientId { get; set; }
        public string Medicament { get; set; } = string.Empty;
        public int Luna { get; set; }
        public string TipMedicament { get; set; } = string.Empty;

        // navigation can be null until EF sets it
        public Pacient? Pacient { get; set; }
    }
}