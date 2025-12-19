namespace MedicinaFamilieMetrici.Models.Dto
{
    public class RetetaReadDto
    {
        public int Id { get; set; }
        public string Medicament { get; set; } = string.Empty;
        public int Luna { get; set; }
        public string TipMedicament { get; set; } = string.Empty;
    }
}