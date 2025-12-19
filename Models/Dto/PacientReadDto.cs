namespace MedicinaFamilieMetrici.Models.Dto
{
    public class PacientReadDto
    {
        public int Id { get; set; }
        public string Nume { get; set; } = string.Empty;
        public int Varsta { get; set; }
        public string DomeniuActivitate { get; set; } = string.Empty;
        public int ReteteCount { get; set; }
        public string[] Boli { get; set; } = new string[0];
        public RetetaReadDto[] Retete { get; set; } = new RetetaReadDto[0];
    }
}