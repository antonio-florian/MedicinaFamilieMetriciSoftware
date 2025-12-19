using MedicinaFamilieMetrici.Models;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MedicinaFamilieMetrici.Models;

namespace MedicinaFamilieMetrici.Repositories
{
    public interface IPacientRepository
    {
        Task<Pacient> AddAsync(Pacient pacient, CancellationToken cancellationToken = default);
        Task<IEnumerable<Pacient>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Pacient?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Pacient>> GetByAgeClassificationAsync(int ageThreshold, bool elderly, CancellationToken cancellationToken = default);
        Task<IEnumerable<Pacient>> GetPatientsWithSameTreatmentAsync(string medicament, CancellationToken cancellationToken = default);
        Task<IEnumerable<Pacient>> GetPatientsWithPrescriptionsPerMonthGreaterThanAsync(int minPerMonth, CancellationToken cancellationToken = default);
        Task<int> CountMedicamenteByTipAsync(string tipMedicament, CancellationToken cancellationToken = default);

        Task<int> CountPatientsByBoalaAsync(string boalaName, CancellationToken cancellationToken = default);
        Task<IEnumerable<Pacient>> GetPatientsByDomeniuAsync(string domeniu, CancellationToken cancellationToken = default);

        Task<Reteta> AddRetetaAsync(int pacientId, Reteta reteta, CancellationToken cancellationToken = default);
        Task<bool> AddBoalaToPacientAsync(int pacientId, string boalaName, CancellationToken cancellationToken = default);

        Task<IEnumerable<Pacient>> GetPatientsByBoalaAsync(string boalaName, CancellationToken cancellationToken = default);

        // New: delete pacient
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}