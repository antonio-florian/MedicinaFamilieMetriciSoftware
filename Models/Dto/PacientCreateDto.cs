using System.ComponentModel.DataAnnotations;

namespace MedicinaFamilieMetrici.Models.Dto
{
    public class PacientCreateDto
    {
        [Required]
        public string Nume { get; set; } = string.Empty;

        [Range(0, 150)]
        public int Varsta { get; set; }

        public string DomeniuActivitate { get; set; } = string.Empty;
    }
}