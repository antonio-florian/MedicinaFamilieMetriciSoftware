using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MedicinaFamilieMetrici.Models;

namespace MedicinaFamilieMetrici.Data
{
    public static class SeedData
    {
        public static void EnsureSeedData(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var db = services.GetRequiredService<AppDbContext>();

            // Apply migrations (creates DB if not present)
            db.Database.Migrate();

            // 1) Seed patients
            if (!db.Pacienti.Any())
            {
                var p1 = new Pacient
                {
                    Nume = "Ion Popescu",
                    Varsta = 72,
                    DomeniuActivitate = "Pensionar",
                    Retete = new List<Reteta>
                    {
                        new Reteta { Medicament = "Paracetamol", Luna = 10, TipMedicament = "Analgezic" },
                        new Reteta { Medicament = "Metformin", Luna = 10, TipMedicament = "Antidiabetic" }
                    }
                };

                var p2 = new Pacient
                {
                    Nume = "Ana Ionescu",
                    Varsta = 34,
                    DomeniuActivitate = "Învățământ",
                    Retete = new List<Reteta>
                    {
                        new Reteta { Medicament = "Ibuprofen", Luna = 9, TipMedicament = "Antiinflamator" },
                        new Reteta { Medicament = "Ibuprofen", Luna = 10, TipMedicament = "Antiinflamator" }
                    }
                };

                var p3 = new Pacient
                {
                    Nume = "Mihai Georgescu",
                    Varsta = 50,
                    DomeniuActivitate = "IT",
                    Retete = new List<Reteta>
                    {
                        new Reteta { Medicament = "Atorvastatin", Luna = 8, TipMedicament = "Cardiovascular" }
                    }
                };

                var p4 = new Pacient
                {
                    Nume = "Antonio",
                    Varsta = 26,
                    DomeniuActivitate = "IT",
                    Retete = new List<Reteta>()
                };

                db.Pacienti.AddRange(p1, p2, p3, p4);
                db.SaveChanges();
            }

            // 2) Seed diseases
            if (!db.Boli.Any())
            {
                db.Boli.AddRange(
                    new Boala { Nume = "Diabet" },
                    new Boala { Nume = "Hipertensiune" },
                    new Boala { Nume = "Astm" }
                );
                db.SaveChanges();
            }

            // 3) Link diseases to patients (idempotent)
            // Load tracked patient entities including their current Boli navigation
            var pacienti = db.Pacienti
                .Include(p => p.Boli)
                .ToList();

            var boli = db.Boli.ToList();

            Boala? FindBoala(string name) =>
                boli.FirstOrDefault(b => string.Equals(b.Nume, name, System.StringComparison.OrdinalIgnoreCase));

            Pacient? FindPacient(string name) =>
                pacienti.FirstOrDefault(p => string.Equals(p.Nume, name, System.StringComparison.OrdinalIgnoreCase));

            // Example links:
            // - Ion Popescu => Diabet, Hipertensiune
            // - Ana Ionescu  => Astm
            // - Mihai Georgescu => (none)
            var ion = FindPacient("Ion Popescu");
            var ana = FindPacient("Ana Ionescu");
            var mihai = FindPacient("Mihai Georgescu");

            var diabet = FindBoala("Diabet");
            var hipert = FindBoala("Hipertensiune");
            var astm = FindBoala("Astm");

            if (ion != null)
            {
                if (diabet != null && !ion.Boli.Any(b => b.Id == diabet.Id))
                {
                    ion.Boli.Add(diabet);
                }

                if (hipert != null && !ion.Boli.Any(b => b.Id == hipert.Id))
                {
                    ion.Boli.Add(hipert);
                }
            }

            if (ana != null)
            {
                if (astm != null && !ana.Boli.Any(b => b.Id == astm.Id))
                {
                    ana.Boli.Add(astm);
                }
            }

            // Save any new relationships
            db.SaveChanges();

            // 4) Ensure additional prescriptions (use actual patient ids rather than hard-coded ones)
            if (!db.Retete.Any())
            {
                var p1Entity = db.Pacienti.FirstOrDefault(p => p.Nume == "Ion Popescu");
                var p2Entity = db.Pacienti.FirstOrDefault(p => p.Nume == "Ana Ionescu");

                var extra = new List<Reteta>();

                if (p1Entity != null)
                {
                    extra.Add(new Reteta { PacientId = p1Entity.Id, Medicament = "Aspirin", Luna = 10, TipMedicament = "Antiplachetar" });
                }

                if (p2Entity != null)
                {
                    extra.Add(new Reteta { PacientId = p2Entity.Id, Medicament = "Ibuprofen", Luna = 10, TipMedicament = "Antiinflamator" });
                }

                if (extra.Any())
                {
                    db.Retete.AddRange(extra);
                    db.SaveChanges();
                }
            }
        }
    }
}