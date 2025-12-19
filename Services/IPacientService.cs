using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MedicinaFamilieMetrici.Models.Dto;
using MedicinaFamilieMetrici.Models;

namespace MedicinaFamilieMetrici.Services
{
    public interface IPacientService
    {
        Task<PacientReadDto> CreateAsync(PacientCreateDto dto, CancellationToken cancellationToken = default);
        Task<IEnumerable<PacientReadDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<PacientReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<PacientReadDto>> GetByAgeClassificationAsync(int ageThreshold, bool elderly, CancellationToken cancellationToken = default);
        Task<IEnumerable<PacientReadDto>> GetPatientsWithSameTreatmentAsync(string medicament, CancellationToken cancellationToken = default);
        Task<IEnumerable<PacientReadDto>> GetPatientsWithPrescriptionsPerMonthGreaterThanAsync(int minPerMonth, CancellationToken cancellationToken = default);
        Task<int> CountMedicamenteByTipAsync(string tipMedicament, CancellationToken cancellationToken = default);

        Task<int> CountPatientsByBoalaAsync(string boalaName, CancellationToken cancellationToken = default);
        Task<IEnumerable<PacientReadDto>> GetPatientsByDomeniuAsync(string domeniu, CancellationToken cancellationToken = default);

        Task<Reteta> AddRetetaAsync(int pacientId, Reteta reteta, CancellationToken cancellationToken = default);
        Task<bool> AddBoalaToPacientAsync(int pacientId, string boalaName, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

        Task<IEnumerable<PacientReadDto>> GetPatientsByBoalaAsync(string boalaName, CancellationToken cancellationToken = default);
    }
}