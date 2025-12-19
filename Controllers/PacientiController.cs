using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;
using MedicinaFamilieMetrici.Models;
using MedicinaFamilieMetrici.Models.Dto;
using MedicinaFamilieMetrici.Services;

namespace MedicinaFamilieMetrici.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PacientiController : ControllerBase
    {
        private readonly IPacientService _service;
        private readonly ILogger<PacientiController> _logger;

        public PacientiController(IPacientService service, ILogger<PacientiController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // Local DTOs for write operations
        public record AddRetetaDto(string Medicament, int Luna, string TipMedicament);


        public record AddBoalaDto(string Nume);

        // 1) Create new pacient
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PacientCreateDto dto, CancellationToken cancellationToken)
        {
            if (dto is null) return BadRequest("Request body is required.");
            if (string.IsNullOrWhiteSpace(dto.Nume)) return BadRequest("Nume is required.");
            if (dto.Varsta < 0) return BadRequest("Varsta must be >= 0.");

            var created = await _service.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // 2) Get all pacienti
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var list = await _service.GetAllAsync(cancellationToken);
            return Ok(list);
        }

        // Get by id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var pacient = await _service.GetByIdAsync(id, cancellationToken);
            if (pacient is null) return NotFound();
            return Ok(pacient);
        }

        // 3) classify by age threshold (elderly / young)
        [HttpGet("classify")]
        public async Task<IActionResult> Classify([FromQuery] int threshold = 65, CancellationToken cancellationToken = default)
        {
            var elderly = await _service.GetByAgeClassificationAsync(threshold, true, cancellationToken);
            var young = await _service.GetByAgeClassificationAsync(threshold, false, cancellationToken);

            return Ok(new
            {
                Threshold = threshold,
                Elderly = elderly,
                Young = young
            });
        }

        // 5) patients with same treatment
        [HttpGet("same-treatment")]
        public async Task<IActionResult> SameTreatment([FromQuery] string medicament, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(medicament)) return BadRequest("medicament query is required.");
            var list = await _service.GetPatientsWithSameTreatmentAsync(medicament, cancellationToken);
            return Ok(list);
        }

        // 6) patients with avg prescriptions per month > min
        [HttpGet("prescriptions-per-month")]
        public async Task<IActionResult> PrescriptionsPerMonth([FromQuery] int min = 1, CancellationToken cancellationToken = default)
        {
            if (min < 0) return BadRequest("min must be >= 0");
            var list = await _service.GetPatientsWithPrescriptionsPerMonthGreaterThanAsync(min, cancellationToken);
            return Ok(list);
        }

        // 7) count medicines by type
        [HttpGet("count-medicamente")]
        public async Task<IActionResult> CountMedicamente([FromQuery] string tip, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(tip)) return BadRequest("tip query is required.");
            var count = await _service.CountMedicamenteByTipAsync(tip, cancellationToken);
            return Ok(new { Tip = tip, Count = count });
        }

        // 4) count patients by disease (simple count)
        [HttpGet("count-by-disease")]
        public async Task<IActionResult> CountByDisease([FromQuery] string boala, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(boala)) return BadRequest("boala query is required.");
            var count = await _service.CountPatientsByBoalaAsync(boala, cancellationToken);
            return Ok(new { boala, count });
        }

        // list patients by domain
        [HttpGet("by-domeniu")]
        public async Task<IActionResult> ByDomeniu([FromQuery] string domeniu, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(domeniu)) return BadRequest("domeniu query is required.");
            var list = await _service.GetPatientsByDomeniuAsync(domeniu, cancellationToken);
            return Ok(list);
        }

        // list patients by disease (returns patient DTOs)
        [HttpGet("by-boala")]
        public async Task<IActionResult> ByBoala([FromQuery] string boala, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(boala)) return BadRequest("boala query is required.");
            var list = await _service.GetPatientsByBoalaAsync(boala, cancellationToken);
            return Ok(list);
        }

        // POST api/v1/pacienti/{id}/retete  (add a prescription)
       
        [HttpPost("{id:int}/retete")]
        public async Task<IActionResult> AddReteta(int id, [FromBody] AddRetetaDto dto, CancellationToken cancellationToken)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.Medicament)) return BadRequest("Invalid reteta.");
            var reteta = new Reteta
            {
                Medicament = dto.Medicament,
                Luna = dto.Luna,
                TipMedicament = dto.TipMedicament
            };

            try
            {
                var created = await _service.AddRetetaAsync(id, reteta, cancellationToken);
                var dtoOut = new RetetaReadDto
                {
                    Id = created.Id,
                    Medicament = created.Medicament,
                    Luna = created.Luna,
                    TipMedicament = created.TipMedicament
                };
                // return full DTO so frontend receives the created object (with id)
                return Ok(dtoOut);
            }
            catch (ArgumentException)
            {
                return NotFound($"Pacient with id {id} not found.");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var deleted = await _service.DeleteAsync(id, cancellationToken);
            if (!deleted) return NotFound(new { message = $"Pacient with id {id} not found." });
            return NoContent();
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportAll(CancellationToken cancellationToken)
        {
            var list = await _service.GetAllAsync(cancellationToken);
            var json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            var bytes = Encoding.UTF8.GetBytes(json);
            return File(bytes, "application/json", "pacienti-export.json");
        }

        // POST api/v1/pacienti/import  -> importă un JSON (array de PacientReadDto)
        [HttpPost("import")]
        public async Task<IActionResult> Import([FromBody] PacientReadDto[] dtos, CancellationToken cancellationToken)
        {
            if (dtos is null || dtos.Length == 0) return BadRequest("No data provided for import.");

            var created = new List<object>();

            foreach (var dto in dtos)
            {
                // Create pacient (use PacientCreateDto)
                var createDto = new PacientCreateDto
                {
                    Nume = dto.Nume,
                    Varsta = dto.Varsta,
                    DomeniuActivitate = dto.DomeniuActivitate
                };

                var createdPacient = await _service.CreateAsync(createDto, cancellationToken);

                // restore boli
                if (dto.Boli != null)
                {
                    foreach (var boala in dto.Boli)
                    {
                        await _service.AddBoalaToPacientAsync(createdPacient.Id, boala, cancellationToken);
                    }
                }

                // restore retete (dacă există)
                if (dto.Retete != null)
                {
                    foreach (var r in dto.Retete)
                    {
                        var ret = new Reteta
                        {
                            Medicament = r.Medicament,
                            Luna = r.Luna,
                            TipMedicament = r.TipMedicament
                        };
                        await _service.AddRetetaAsync(createdPacient.Id, ret, cancellationToken);
                    }
                }

                created.Add(new { id = createdPacient.Id, nume = createdPacient.Nume });
            }

            return Ok(new { imported = created.Count, details = created });
        }



        // POST api/v1/pacienti/{id}/boli  (link or create disease and attach)
        [HttpPost("{id:int}/boli")]
        public async Task<IActionResult> AddBoala(int id, [FromBody] AddBoalaDto dto, CancellationToken cancellationToken)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.Nume)) return BadRequest("Invalid boala name.");
            var ok = await _service.AddBoalaToPacientAsync(id, dto.Nume, cancellationToken);
            if (!ok) return NotFound($"Pacient with id {id} not found.");
            return Ok(new { message = "Boala linked." });
        }
    }
}