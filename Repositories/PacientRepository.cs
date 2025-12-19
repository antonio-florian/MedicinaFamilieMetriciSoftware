using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MedicinaFamilieMetrici.Data;
using System.Text.Json;
using MedicinaFamilieMetrici.Models;

namespace MedicinaFamilieMetrici.Repositories
{
    public class PacientRepository : IPacientRepository
    {
        private readonly AppDbContext _db;

        public PacientRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Pacient> AddAsync(Pacient pacient, CancellationToken cancellationToken = default)
        {
            _db.Pacienti.Add(pacient);
            await _db.SaveChangesAsync(cancellationToken);
            return pacient;
        }

        public async Task<IEnumerable<Pacient>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _db.Pacienti
                .AsNoTracking()
                .Include(p => p.Retete)
                .Include(p => p.Boli)
                .ToListAsync(cancellationToken);
        }

        public async Task<Pacient?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _db.Pacienti
                .AsNoTracking()
                .Include(p => p.Retete)
                .Include(p => p.Boli)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<Pacient>> GetByAgeClassificationAsync(int ageThreshold, bool elderly, CancellationToken cancellationToken = default)
        {
            if (elderly)
            {
                return await _db.Pacienti
                    .AsNoTracking()
                    .Include(p => p.Retete)
                    .Include(p => p.Boli)
                    .Where(p => p.Varsta >= ageThreshold)
                    .ToListAsync(cancellationToken);
            }

            return await _db.Pacienti
                .AsNoTracking()
                .Include(p => p.Retete)
                .Include(p => p.Boli)
                .Where(p => p.Varsta < ageThreshold)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Pacient>> GetPatientsWithSameTreatmentAsync(string medicament, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(medicament)) return Array.Empty<Pacient>();

            var pacientIds = await _db.Retete
                .AsNoTracking()
                .Where(r => r.Medicament == medicament)
                .Select(r => r.PacientId)
                .Distinct()
                .ToListAsync(cancellationToken);

            if (!pacientIds.Any()) return Array.Empty<Pacient>();

            return await _db.Pacienti
                .AsNoTracking()
                .Include(p => p.Retete)
                .Include(p => p.Boli)
                .Where(p => pacientIds.Contains(p.Id))
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Pacient>> GetPatientsWithPrescriptionsPerMonthGreaterThanAsync(int minPerMonth, CancellationToken cancellationToken = default)
        {
            if (minPerMonth < 0) return Array.Empty<Pacient>();

            var query = _db.Retete
                .AsNoTracking()
                .GroupBy(r => new { r.PacientId, r.Luna })
                .Select(g => new { g.Key.PacientId, CountPerMonth = g.Count() })
                .GroupBy(x => x.PacientId)
                .Select(g => new
                {
                    PacientId = g.Key,
                    AveragePerMonth = g.Average(x => x.CountPerMonth)
                })
                .Where(x => x.AveragePerMonth > minPerMonth);

            var pacientIds = await query.Select(x => x.PacientId).ToListAsync(cancellationToken);
            if (!pacientIds.Any()) return Array.Empty<Pacient>();

            return await _db.Pacienti
                .AsNoTracking()
                .Include(p => p.Retete)
                .Include(p => p.Boli)
                .Where(p => pacientIds.Contains(p.Id))
                .ToListAsync(cancellationToken);
        }

        public async Task<int> CountMedicamenteByTipAsync(string tipMedicament, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(tipMedicament)) return 0;

            return await _db.Retete
                .AsNoTracking()
                .CountAsync(r => r.TipMedicament == tipMedicament, cancellationToken);
        }

        public async Task<int> CountPatientsByBoalaAsync(string boalaName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(boalaName)) return 0;

            // Use case-insensitive matching
            return await _db.Pacienti
                .AsNoTracking()
                .Include(p => p.Boli)
                .CountAsync(p => p.Boli.Any(b => EF.Functions.Like(b.Nume, boalaName)), cancellationToken);
        }

        public async Task<IEnumerable<Pacient>> GetPatientsByDomeniuAsync(string domeniu, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(domeniu)) return Enumerable.Empty<Pacient>();

            var lower = domeniu.ToLowerInvariant();
            return await _db.Pacienti
                .AsNoTracking()
                .Include(p => p.Retete)
                .Include(p => p.Boli)
                .Where(p => p.DomeniuActivitate != null && p.DomeniuActivitate.ToLower() == lower)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Pacient>> GetPatientsByBoalaAsync(string boalaName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(boalaName)) return Enumerable.Empty<Pacient>();

            var pattern = boalaName;
            return await _db.Pacienti
                .AsNoTracking()
                .Include(p => p.Retete)
                .Include(p => p.Boli)
                .Where(p => p.Boli.Any(b => EF.Functions.Like(b.Nume, pattern)))
                .ToListAsync(cancellationToken);
        }

        public async Task<Reteta> AddRetetaAsync(int pacientId, Reteta reteta, CancellationToken cancellationToken = default)
        {
            var pacient = await _db.Pacienti.FindAsync(new object[] { pacientId }, cancellationToken);
            if (pacient is null) throw new ArgumentException("Pacient not found", nameof(pacientId));

            reteta.PacientId = pacientId;
            _db.Retete.Add(reteta);

            // Persist reteta first so reteta.Id is generated
            await _db.SaveChangesAsync(cancellationToken);

            // Now create outbox message with actual reteta.Id
            var outbox = new OutboxMessage
            {
                Type = "RetetaCreated",
                Payload = JsonSerializer.Serialize(new
                {
                    RetetaId = reteta.Id,
                    Medicament = reteta.Medicament,
                    Luna = reteta.Luna,
                    TipMedicament = reteta.TipMedicament,
                    PacientId = pacientId
                }),
                OccurredAt = DateTime.UtcNow,
                Processed = false
            };
            _db.OutboxMessages.Add(outbox);
            await _db.SaveChangesAsync(cancellationToken);

            return reteta;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var pacient = await _db.Pacienti.FindAsync(new object[] { id }, cancellationToken);
            if (pacient is null) return false;

            _db.Pacienti.Remove(pacient);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }



        public async Task<bool> AddBoalaToPacientAsync(int pacientId, string boalaName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(boalaName)) return false;

            var pacient = await _db.Pacienti
                .Include(p => p.Boli)
                .FirstOrDefaultAsync(p => p.Id == pacientId, cancellationToken);

            if (pacient is null) return false;

            var boala = await _db.Boli.FirstOrDefaultAsync(b => b.Nume.ToLower() == boalaName.ToLower(), cancellationToken);
            if (boala is null)
            {
                boala = new Boala { Nume = boalaName };
                _db.Boli.Add(boala);
                await _db.SaveChangesAsync(cancellationToken);
            }

            if (!pacient.Boli.Any(b => b.Id == boala.Id))
            {
                pacient.Boli.Add(boala);
                await _db.SaveChangesAsync(cancellationToken);
            }

            return true;
        }
    }
}