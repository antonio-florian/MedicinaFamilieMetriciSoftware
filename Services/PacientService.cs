using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MedicinaFamilieMetrici.Models;
using MedicinaFamilieMetrici.Models.Dto;
using MedicinaFamilieMetrici.Repositories;

namespace MedicinaFamilieMetrici.Services
{
    public class PacientService : IPacientService
    {
        private readonly IPacientRepository _repo;

        public PacientService(IPacientRepository repo)
        {
            _repo = repo;
        }

        public async Task<PacientReadDto> CreateAsync(PacientCreateDto dto, CancellationToken cancellationToken = default)
        {
            var pacient = new Pacient
            {
                Nume = dto.Nume,
                Varsta = dto.Varsta,
                DomeniuActivitate = dto.DomeniuActivitate,
                Retete = new List<Reteta>(),
                Boli = new List<Boala>()
            };

            var created = await _repo.AddAsync(pacient, cancellationToken);
            return MapToReadDto(created);
        }

        public async Task<IEnumerable<PacientReadDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var list = await _repo.GetAllAsync(cancellationToken);
            return list.Select(MapToReadDto);
        }

        public async Task<PacientReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var pacient = await _repo.GetByIdAsync(id, cancellationToken);
            return pacient is null ? null : MapToReadDto(pacient);
        }

        public async Task<IEnumerable<PacientReadDto>> GetByAgeClassificationAsync(int ageThreshold, bool elderly, CancellationToken cancellationToken = default)
        {
            var list = await _repo.GetByAgeClassificationAsync(ageThreshold, elderly, cancellationToken);
            return list.Select(MapToReadDto);
        }

        public async Task<IEnumerable<PacientReadDto>> GetPatientsWithSameTreatmentAsync(string medicament, CancellationToken cancellationToken = default)
        {
            var list = await _repo.GetPatientsWithSameTreatmentAsync(medicament, cancellationToken);
            return list.Select(MapToReadDto);
        }

        public async Task<IEnumerable<PacientReadDto>> GetPatientsWithPrescriptionsPerMonthGreaterThanAsync(int minPerMonth, CancellationToken cancellationToken = default)
        {
            var list = await _repo.GetPatientsWithPrescriptionsPerMonthGreaterThanAsync(minPerMonth, cancellationToken);
            return list.Select(MapToReadDto);
        }

        public Task<int> CountMedicamenteByTipAsync(string tipMedicament, CancellationToken cancellationToken = default)
        {
            return _repo.CountMedicamenteByTipAsync(tipMedicament, cancellationToken);
        }

        public Task<int> CountPatientsByBoalaAsync(string boalaName, CancellationToken cancellationToken = default)
        {
            return _repo.CountPatientsByBoalaAsync(boalaName, cancellationToken);
        }

        public async Task<IEnumerable<PacientReadDto>> GetPatientsByDomeniuAsync(string domeniu, CancellationToken cancellationToken = default)
        {
            var list = await _repo.GetPatientsByDomeniuAsync(domeniu, cancellationToken);
            return list.Select(MapToReadDto);
        }

        public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            return _repo.DeleteAsync(id, cancellationToken);
        }

        public Task<Reteta> AddRetetaAsync(int pacientId, Reteta reteta, CancellationToken cancellationToken = default)
        {
            return _repo.AddRetetaAsync(pacientId, reteta, cancellationToken);
        }

        public Task<bool> AddBoalaToPacientAsync(int pacientId, string boalaName, CancellationToken cancellationToken = default)
        {
            return _repo.AddBoalaToPacientAsync(pacientId, boalaName, cancellationToken);
        }

        public async Task<IEnumerable<PacientReadDto>> GetPatientsByBoalaAsync(string boalaName, CancellationToken cancellationToken = default)
        {
            var list = await _repo.GetPatientsByBoalaAsync(boalaName, cancellationToken);
            return list.Select(MapToReadDto);
        }

        private static PacientReadDto MapToReadDto(Pacient p)
        {
            return new PacientReadDto
            {
                Id = p.Id,
                Nume = p.Nume,
                Varsta = p.Varsta,
                DomeniuActivitate = p.DomeniuActivitate,
                ReteteCount = p.Retete?.Count ?? 0,
                Boli = p.Boli?.Select(b => b.Nume).ToArray() ?? new string[0],
                Retete = p.Retete?.Select(r => new RetetaReadDto
                {
                    Id = r.Id,
                    Medicament = r.Medicament,
                    Luna = r.Luna,
                    TipMedicament = r.TipMedicament
                }).ToArray() ?? new RetetaReadDto[0]
            };
        }
    }
}