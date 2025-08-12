using Microsoft.EntityFrameworkCore;
using System.Text;
using ExcelDataReader;
using Uapa.Test.Domain.Entities;
using Uapa.Test.Infrastructure.Persistence.Context;

namespace Uapa.Test.Infrastructure.Persistence.Seeds
{
    public static class DataSeeder
    {
        /// Crea TIPO DOMINIO: LUGARES y DOMINIOS: DEPARTAMENTO / MUNICIPIO (idempotente).
        public static async Task SeedCoreAsync(AppDbContext db, CancellationToken ct = default)
        {
            var tipo = await db.DomainTypes.FirstOrDefaultAsync(t => t.Name == "LUGARES", ct);
            if (tipo is null)
            {
                tipo = new DomainType { Name = "LUGARES", Description = "Catálogo de lugares", IsActive = true };
                db.DomainTypes.Add(tipo);
                await db.SaveChangesAsync(ct);
            }

            if (!await db.Domains.AnyAsync(d => d.DomainTypeId == tipo.Id && d.Description == "DEPARTAMENTO", ct))
                db.Domains.Add(new Domain.Entities.Domain { DomainTypeId = tipo.Id, Abbreviation = "DEPTO", Description = "DEPARTAMENTO", IsActive = true });

            if (!await db.Domains.AnyAsync(d => d.DomainTypeId == tipo.Id && d.Description == "MUNICIPIO", ct))
                db.Domains.Add(new Domain.Entities.Domain { DomainTypeId = tipo.Id, Abbreviation = "MUN", Description = "MUNICIPIO", IsActive = true });

            if (db.ChangeTracker.HasChanges())
                await db.SaveChangesAsync(ct);
        }

        /// Carga TLUGAR desde hoja "Municipios" del Excel. Columnas: 0=COD_DEPTO,1=NOM_DEPTO,2=COD_MPIO,3=NOM_MPIO
        public static async Task SeedPlacesFromDivipolaAsync(AppDbContext db, string excelPath, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(excelPath) || !File.Exists(excelPath)) return;

            var domDepto = await db.Domains.SingleAsync(d => d.Abbreviation == "DEPTO", ct);
            var domMun = await db.Domains.SingleAsync(d => d.Abbreviation == "MUN", ct);

            var deptoIndex = await db.Places
                .Where(p => p.PlaceTypeDomainId == domDepto.Id)
                .ToDictionaryAsync(p => p.Code, p => p.Id, ct);

            // necesario para ExcelDataReader
            System.Text.Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            using var stream = File.Open(excelPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = ExcelReaderFactory.CreateReader(stream);
            var ds = reader.AsDataSet(); // requiere paquete ExcelDataReader.DataSet

            var table = ds.Tables["Municipios"] ?? ds.Tables[0];

            // En tu archivo los datos comienzan en la fila 11 (0-based)
            int firstDataRow = 11;

            db.ChangeTracker.AutoDetectChangesEnabled = false;
            var batch = 0;

            static string? CleanCode(object? cell, int pad)
            {
                var s = (cell ?? "").ToString()!.Trim();
                if (string.IsNullOrEmpty(s) || s.Equals("nan", StringComparison.OrdinalIgnoreCase)) return null;
                s = new string(s.Where(char.IsDigit).ToArray());
                if (string.IsNullOrEmpty(s)) return null;
                if (s.Length > pad) s = s[..pad];
                return s.PadLeft(pad, '0');
            }

            for (int i = firstDataRow; i < table.Rows.Count; i++)
            {
                var row = table.Rows[i];
                var codDepto = CleanCode(row[0], 2);
                var nomDepto = row[1]?.ToString()?.Trim();
                var codMpio = CleanCode(row[2], 5);
                var nomMpio = row[3]?.ToString()?.Trim();

                if (codDepto is null || codMpio is null) continue;

                // Departamento
                if (!deptoIndex.ContainsKey(codDepto))
                {
                    var dpto = new Place
                    {
                        ListDomainId = domDepto.Id,
                        PlaceTypeDomainId = domDepto.Id,
                        Code = codDepto,
                        Description = nomDepto ?? "",
                        IsActive = true
                    };
                    db.Places.Add(dpto);
                    await db.SaveChangesAsync(ct);    
                    deptoIndex[codDepto] = dpto.Id;
                }

                // Municipio (si falta)
                bool exists = await db.Places.AnyAsync(p =>
                    p.PlaceTypeDomainId == domMun.Id && p.Code == codMpio, ct);

                if (!exists)
                {
                    db.Places.Add(new Place
                    {
                        ListDomainId = domMun.Id,
                        PlaceTypeDomainId = domMun.Id,
                        Code = codMpio,
                        Description = nomMpio ?? "",
                        ParentPlaceId = deptoIndex[codDepto],
                        IsActive = true
                    });
                    batch++;
                }

                if (batch >= 500)
                {
                    await db.SaveChangesAsync(ct);
                    batch = 0;
                }
            }

            if (batch > 0)
                await db.SaveChangesAsync(ct);

            db.ChangeTracker.AutoDetectChangesEnabled = true;
        }
    }

}
