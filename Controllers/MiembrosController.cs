using System.Globalization;
using System.Text;
using LamaMembers.App.Data;
using LamaMembers.App.Dtos;
using LamaMembers.App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LamaMembers.App.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MiembrosController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ILogger<MiembrosController> _logger;

    public MiembrosController(AppDbContext db, ILogger<MiembrosController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<MiembroDto>>> Get(
        [FromQuery] string? search,
        [FromQuery] string? ciudad,
        [FromQuery] string? rango,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? sort = "nombre")
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 10;

        var query = _db.Miembros.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            query = query.Where(m =>
                m.Nombre.ToLower().Contains(s) ||
                m.Apellido.ToLower().Contains(s) ||
                (m.CorreoElectronico ?? string.Empty).ToLower().Contains(s) ||
                (m.PlacaMatricula ?? string.Empty).ToLower().Contains(s) ||
                (m.Cedula ?? string.Empty).ToLower().Contains(s) ||
                (m.Celular ?? string.Empty).ToLower().Contains(s) ||
                (m.NumeroMiembro != null && m.NumeroMiembro.Value.ToString().Contains(s)));
        }

        if (!string.IsNullOrWhiteSpace(ciudad))
        {
            query = query.Where(m => m.Ciudad == ciudad);
        }

        if (!string.IsNullOrWhiteSpace(rango))
        {
            query = query.Where(m => m.Rango == rango);
        }

        var descending = sort?.StartsWith("-") == true;
        var sortField = sort?.TrimStart('-')?.ToLowerInvariant() ?? "nombre";

        query = sortField switch
        {
            "apellido" => descending ? query.OrderByDescending(m => m.Apellido).ThenBy(m => m.Nombre)
                                     : query.OrderBy(m => m.Apellido).ThenBy(m => m.Nombre),
            _ => descending ? query.OrderByDescending(m => m.Nombre)
                            : query.OrderBy(m => m.Nombre)
        };

        var total = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new MiembroDto
            {
                Id = m.Id,
                Nombre = m.Nombre,
                Apellido = m.Apellido,
                NumeroMiembro = m.NumeroMiembro,
                Cargo = m.Cargo,
                CorreoElectronico = m.CorreoElectronico,
                Celular = m.Celular,
                FechaIngreso = m.FechaIngreso,
                FechaNacimiento = m.FechaNacimiento,
                Direccion = m.Direccion,
                Cedula = m.Cedula,
                RH = m.RH,
                EPS = m.EPS,
                Padrino = m.Padrino,
                FotoUrl = m.FotoUrl,
                ContactoEmergenciaNombre = m.ContactoEmergenciaNombre,
                ContactoEmergenciaTelefono = m.ContactoEmergenciaTelefono,
                ContactoEmergenciaRelacion = m.ContactoEmergenciaRelacion,
                Ciudad = m.Ciudad,
                Rango = m.Rango,
                Estatus = m.Estatus,
                PlacaMatricula = m.PlacaMatricula,
                Moto = m.Moto,
                AnoModelo = m.AnoModelo,
                Marca = m.Marca,
                CilindrajeCC = m.CilindrajeCC,
                FechaExpedicionLicenciaConduccion = m.FechaExpedicionLicenciaConduccion,
                FechaExpedicionSOAT = m.FechaExpedicionSOAT
            })
            .ToListAsync();

        var result = new PagedResult<MiembroDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MiembroDto>> GetById(int id)
    {
        var m = await _db.Miembros.FindAsync(id);
        if (m is null) return NotFound();

        return Ok(new MiembroDto
        {
            Id = m.Id,
            Nombre = m.Nombre,
            Apellido = m.Apellido,
            NumeroMiembro = m.NumeroMiembro,
            Cargo = m.Cargo,
            CorreoElectronico = m.CorreoElectronico,
            Celular = m.Celular,
            FechaIngreso = m.FechaIngreso,
            FechaNacimiento = m.FechaNacimiento,
            Direccion = m.Direccion,
            Cedula = m.Cedula,
            RH = m.RH,
            EPS = m.EPS,
            Padrino = m.Padrino,
            FotoUrl = m.FotoUrl,
            ContactoEmergenciaNombre = m.ContactoEmergenciaNombre,
            ContactoEmergenciaTelefono = m.ContactoEmergenciaTelefono,
            ContactoEmergenciaRelacion = m.ContactoEmergenciaRelacion,
            Ciudad = m.Ciudad,
            Rango = m.Rango,
            Estatus = m.Estatus,
            PlacaMatricula = m.PlacaMatricula,
            Moto = m.Moto,
            AnoModelo = m.AnoModelo,
            Marca = m.Marca,
            CilindrajeCC = m.CilindrajeCC,
            FechaExpedicionLicenciaConduccion = m.FechaExpedicionLicenciaConduccion,
            FechaExpedicionSOAT = m.FechaExpedicionSOAT
        });
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardStatsDto>> GetDashboard()
    {
        var query = _db.Miembros.AsNoTracking();
        var total = await query.CountAsync();

        var now = DateTime.UtcNow;
        var last30 = now.AddDays(-30);
        var prev30 = last30.AddDays(-30);

        var nuevosUltimoMes = await query.CountAsync(m => m.CreatedAt >= last30);
        var prev30Count = await query.CountAsync(m => m.CreatedAt >= prev30 && m.CreatedAt < last30);

        var rangoData = await query
            .GroupBy(m => m.Rango)
            .Select(g => new { Nombre = g.Key, Valor = g.Count() })
            .OrderByDescending(x => x.Valor)
            .ToListAsync();

        var ciudadData = await query
            .GroupBy(m => m.Ciudad)
            .Select(g => new { Nombre = g.Key, Valor = g.Count() })
            .OrderByDescending(x => x.Valor)
            .Take(6)
            .ToListAsync();

        var monthsBack = 6;
        var firstMonth = new DateTime(now.Year, now.Month, 1).AddMonths(-(monthsBack - 1));
        var monthlyRaw = await query
            .Where(m => m.CreatedAt >= firstMonth)
            .GroupBy(m => new { m.CreatedAt.Year, m.CreatedAt.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Valor = g.Count() })
            .ToListAsync();

        var culture = CultureInfo.GetCultureInfo("es-CO");
        var trend = Enumerable.Range(0, monthsBack)
            .Select(offset =>
            {
                var date = firstMonth.AddMonths(offset);
                var found = monthlyRaw.FirstOrDefault(x => x.Year == date.Year && x.Month == date.Month);
                return new TrendPointDto
                {
                    Label = culture.TextInfo.ToTitleCase(date.ToString("MMM yy", culture)),
                    Valor = found?.Valor ?? 0
                };
            })
            .ToList();

        var rangoStats = rangoData
            .Select(x => new CategoryStatDto
            {
                Nombre = string.IsNullOrWhiteSpace(x.Nombre) ? "Sin rango" : x.Nombre,
                Valor = x.Valor,
                Porcentaje = total == 0 ? 0 : Math.Round((double)x.Valor / total * 100, 1)
            })
            .ToList();

        var ciudadStats = ciudadData
            .Select(x => new CategoryStatDto
            {
                Nombre = string.IsNullOrWhiteSpace(x.Nombre) ? "Sin ciudad" : x.Nombre,
                Valor = x.Valor,
                Porcentaje = total == 0 ? 0 : Math.Round((double)x.Valor / total * 100, 1)
            })
            .ToList();

        double crecimiento;
        if (prev30Count == 0)
        {
            crecimiento = nuevosUltimoMes > 0 ? 100 : 0;
        }
        else
        {
            crecimiento = Math.Round(((double)(nuevosUltimoMes - prev30Count) / prev30Count) * 100, 1);
        }

        int CountByName(IEnumerable<CategoryStatDto> data, string name)
            => data.FirstOrDefault(r => string.Equals(r.Nombre, name, StringComparison.OrdinalIgnoreCase))?.Valor ?? 0;

        var stats = new DashboardStatsDto
        {
            TotalMiembros = total,
            NuevosUltimoMes = nuevosUltimoMes,
            Prospectos = CountByName(rangoStats, "Prospect"),
            Rockets = CountByName(rangoStats, "Rockets"),
            FullColors = CountByName(rangoStats, "Full Color"),
            CrecimientoPorcentual = crecimiento,
            Rangos = rangoStats,
            Ciudades = ciudadStats,
            TendenciaAltas = trend
        };

        stats.Insights = BuildInsights(stats);
        stats.Reportes = BuildReports(stats);

        return Ok(stats);
    }

    [HttpPost]
    public async Task<ActionResult<MiembroDto>> Create(MiembroDto dto)
    {
        var entity = new Miembro();
        MapMiembro(entity, dto);
        entity.UpdatedBy = User.Identity?.Name ?? "api";

        _db.Miembros.Add(entity);
        await _db.SaveChangesAsync();

        dto.Id = entity.Id;
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, MiembroDto dto)
    {
        var entity = await _db.Miembros.FindAsync(id);
        if (entity is null) return NotFound();

        MapMiembro(entity, dto);
        entity.UpdatedBy = User.Identity?.Name ?? "api";

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.Miembros.FindAsync(id);
        if (entity is null) return NotFound();

        _db.Miembros.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }

        [HttpGet("export")]
    public async Task<IActionResult> Export(
        [FromQuery] string? search,
        [FromQuery] string? ciudad,
        [FromQuery] string? rango,
        [FromQuery] string? sort = "nombre")
    {
        var query = _db.Miembros.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            query = query.Where(m =>
                m.Nombre.ToLower().Contains(s) ||
                m.Apellido.ToLower().Contains(s) ||
                (m.CorreoElectronico ?? string.Empty).ToLower().Contains(s) ||
                (m.PlacaMatricula ?? string.Empty).ToLower().Contains(s) ||
                (m.Cedula ?? string.Empty).ToLower().Contains(s) ||
                (m.Celular ?? string.Empty).ToLower().Contains(s) ||
                (m.NumeroMiembro != null && m.NumeroMiembro.Value.ToString().Contains(s)));
        }

        if (!string.IsNullOrWhiteSpace(ciudad))
        {
            query = query.Where(m => m.Ciudad == ciudad);
        }

        if (!string.IsNullOrWhiteSpace(rango))
        {
            query = query.Where(m => m.Rango == rango);
        }

        var descending = sort?.StartsWith("-") == true;
        var sortField = sort?.TrimStart('-')?.ToLowerInvariant() ?? "nombre";

        query = sortField switch
        {
            "apellido" => descending ? query.OrderByDescending(m => m.Apellido).ThenBy(m => m.Nombre)
                                     : query.OrderBy(m => m.Apellido).ThenBy(m => m.Nombre),
            _ => descending ? query.OrderByDescending(m => m.Nombre)
                            : query.OrderBy(m => m.Nombre)
        };

        var list = await query.ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Nombre,Apellido,NumeroMiembro,Cargo,CorreoElectronico,Celular,FechaIngreso,FechaNacimiento,Direccion,Cedula,RH,EPS,Padrino,FotoUrl,ContactoEmergenciaNombre,ContactoEmergenciaTelefono,ContactoEmergenciaRelacion,Ciudad,Rango,Estatus,PlacaMatricula,Moto,AnoModelo,Marca,CilindrajeCC,FechaExpedicionLicenciaConduccion,FechaExpedicionSOAT");

        string CsvEscape(string? v) =>
            "\"" + (v ?? string.Empty).Replace("\"", "\"\"") + "\"";
        string FormatDate(DateTime? d) => d?.ToString("yyyy-MM-dd") ?? string.Empty;
        string FormatNullableInt(int? value) => value?.ToString() ?? string.Empty;

        foreach (var m in list)
        {
            sb.AppendLine(string.Join(",", new[]
            {
                CsvEscape(m.Nombre),
                CsvEscape(m.Apellido),
                CsvEscape(m.NumeroMiembro?.ToString()),
                CsvEscape(m.Cargo),
                CsvEscape(m.CorreoElectronico),
                CsvEscape(m.Celular),
                CsvEscape(FormatDate(m.FechaIngreso)),
                CsvEscape(FormatDate(m.FechaNacimiento)),
                CsvEscape(m.Direccion),
                CsvEscape(m.Cedula),
                CsvEscape(m.RH),
                CsvEscape(m.EPS),
                CsvEscape(m.Padrino),
                CsvEscape(m.FotoUrl),
                CsvEscape(m.ContactoEmergenciaNombre),
                CsvEscape(m.ContactoEmergenciaTelefono),
                CsvEscape(m.ContactoEmergenciaRelacion),
                CsvEscape(m.Ciudad),
                CsvEscape(m.Rango),
                CsvEscape(m.Estatus),
                CsvEscape(m.PlacaMatricula),
                CsvEscape(m.Moto),
                CsvEscape(FormatNullableInt(m.AnoModelo)),
                CsvEscape(m.Marca),
                CsvEscape(FormatNullableInt(m.CilindrajeCC)),
                CsvEscape(FormatDate(m.FechaExpedicionLicenciaConduccion)),
                CsvEscape(FormatDate(m.FechaExpedicionSOAT))
            }));
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", "miembros.csv");
    }


    [HttpPost("import")]
    public async Task<IActionResult> Import(IFormFile file)
    {
        if (file is null || file.Length == 0)
            return BadRequest("Archivo CSV requerido.");

        using var stream = file.OpenReadStream();
        using var reader = new StreamReader(stream);

        string? line;
        bool isHeader = true;
        int imported = 0;

        while ((line = await reader.ReadLineAsync()) != null)
        {
            if (isHeader)
            {
                isHeader = false;
                continue;
            }

            if (string.IsNullOrWhiteSpace(line))
                continue;

            var parts = ParseCsvLine(line);
            if (parts.Length < 7)
                continue;

            string Get(int idx) => idx < parts.Length ? parts[idx] : string.Empty;
            int? ParseNullableInt(int idx)
                => int.TryParse(Get(idx), out var number) ? number : null;
            DateTime? ParseNullableDate(int idx)
                => DateTime.TryParse(Get(idx), out var dt) ? dt : null;

            var entity = new Miembro
            {
                Nombre = Get(0),
                Apellido = Get(1),
                NumeroMiembro = ParseNullableInt(2),
                Cargo = Get(3),
                CorreoElectronico = Get(4),
                Celular = Get(5),
                FechaIngreso = ParseNullableDate(6),
                FechaNacimiento = ParseNullableDate(7),
                Direccion = Get(8),
                Cedula = Get(9),
                RH = Get(10),
                EPS = Get(11),
                Padrino = Get(12),
                FotoUrl = Get(13),
                ContactoEmergenciaNombre = Get(14),
                ContactoEmergenciaTelefono = Get(15),
                ContactoEmergenciaRelacion = Get(16),
                Ciudad = Get(17),
                Rango = Get(18),
                Estatus = Get(19),
                PlacaMatricula = Get(20),
                Moto = Get(21),
                AnoModelo = ParseNullableInt(22),
                Marca = Get(23),
                CilindrajeCC = ParseNullableInt(24),
                FechaExpedicionLicenciaConduccion = ParseNullableDate(25),
                FechaExpedicionSOAT = ParseNullableDate(26),
                UpdatedBy = User.Identity?.Name ?? "import"
            };

            _db.Miembros.Add(entity);
            imported++;
        }

        await _db.SaveChangesAsync();

        return Ok(new { imported });
    }

    private static void MapMiembro(Miembro entity, MiembroDto dto)
    {
        entity.Nombre = dto.Nombre;
        entity.Apellido = dto.Apellido;
        entity.NumeroMiembro = dto.NumeroMiembro;
        entity.Cargo = dto.Cargo;
        entity.CorreoElectronico = dto.CorreoElectronico;
        entity.Celular = dto.Celular;
        entity.FechaIngreso = dto.FechaIngreso;
        entity.FechaNacimiento = dto.FechaNacimiento;
        entity.Direccion = dto.Direccion;
        entity.Cedula = dto.Cedula;
        entity.RH = dto.RH;
        entity.EPS = dto.EPS;
        entity.Padrino = dto.Padrino;
        entity.FotoUrl = dto.FotoUrl;
        entity.ContactoEmergenciaNombre = dto.ContactoEmergenciaNombre;
        entity.ContactoEmergenciaTelefono = dto.ContactoEmergenciaTelefono;
        entity.ContactoEmergenciaRelacion = dto.ContactoEmergenciaRelacion;
        entity.Ciudad = dto.Ciudad;
        entity.Rango = dto.Rango;
        entity.Estatus = dto.Estatus;
        entity.PlacaMatricula = dto.PlacaMatricula;
        entity.Moto = dto.Moto;
        entity.AnoModelo = dto.AnoModelo;
        entity.Marca = dto.Marca;
        entity.CilindrajeCC = dto.CilindrajeCC;
        entity.FechaExpedicionLicenciaConduccion = dto.FechaExpedicionLicenciaConduccion;
        entity.FechaExpedicionSOAT = dto.FechaExpedicionSOAT;
    }

    private static string[] ParseCsvLine(string line)
    {
        var values = new List<string>();
        var sb = new StringBuilder();
        bool inQuotes = false;

        foreach (var c in line)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (c == ',' && !inQuotes)
            {
                values.Add(sb.ToString());
                sb.Clear();
            }
            else
            {
                sb.Append(c);
            }
        }

        values.Add(sb.ToString());
        return values.ToArray();
    }

    private static List<InsightDto> BuildInsights(DashboardStatsDto stats)
    {
        var insights = new List<InsightDto>();

        if (stats.Ciudades.Any())
        {
            var topCity = stats.Ciudades.First();
            insights.Add(new InsightDto
            {
                Titulo = "Cobertura geografica",
                Detalle = $"{topCity.Nombre} concentra {topCity.Porcentaje:F1}% de la base activa."
            });
        }

        if (stats.Rangos.Any())
        {
            var topRank = stats.Rangos.First();
            insights.Add(new InsightDto
            {
                Titulo = "Rango dominante",
                Detalle = $"{topRank.Nombre} representa {topRank.Porcentaje:F1}% de los miembros."
            });
        }

        var peakMonth = stats.TendenciaAltas.OrderByDescending(t => t.Valor).FirstOrDefault();
        if (peakMonth is not null)
        {
            insights.Add(new InsightDto
            {
                Titulo = "Pico de altas",
                Detalle = $"{peakMonth.Label} registro {peakMonth.Valor} nuevas altas."
            });
        }

        insights.Add(new InsightDto
        {
            Titulo = "Tendencia mensual",
            Detalle = $"Variacion mensual de {stats.CrecimientoPorcentual:+0.0;-0.0;0}% respecto al periodo anterior."
        });

        return insights;
    }

    private static List<ReportSummaryDto> BuildReports(DashboardStatsDto stats)
    {
        var reports = new List<ReportSummaryDto>();

        if (stats.Rangos.Any())
        {
            var full = stats.FullColors;
            var rockets = stats.Rockets;
            var prospects = stats.Prospectos;
            reports.Add(new ReportSummaryDto
            {
                Titulo = "Pipeline de rangos",
                Descripcion = $"Full Color: {full}, Rockets: {rockets}, Prospectos: {prospects}. Asegurar planes de graduacion para mantener el flujo.",
                Categoria = "rangos"
            });
        }

        if (stats.Ciudades.Any())
        {
            var topCities = stats.Ciudades.Take(3);
            var resumenCiudades = string.Join(", ", topCities.Select(c => $"{c.Nombre} ({c.Valor})"));
            reports.Add(new ReportSummaryDto
            {
                Titulo = "Capitulos prioritarios",
                Descripcion = $"Top ciudades: {resumenCiudades}. Representan {topCities.Sum(c => c.Porcentaje):F1}% de los registros.",
                Categoria = "territorial"
            });
        }

        if (stats.TendenciaAltas.Any())
        {
            var ultimo = stats.TendenciaAltas.Last();
            var avg = stats.TendenciaAltas.Average(t => t.Valor);
            reports.Add(new ReportSummaryDto
            {
                Titulo = "Tendencia de reclutamiento",
                Descripcion = $"{ultimo.Label} cerro con {ultimo.Valor} altas (promedio {avg:F1} en 6 meses). Mantener actividades de captacion.",
                Categoria = "crecimiento"
            });
        }

        if (!reports.Any())
        {
            reports.Add(new ReportSummaryDto
            {
                Titulo = "Sin datos suficientes",
                Descripcion = "Agrega miembros para habilitar los reportes automaticos.",
                Categoria = "alerta"
            });
        }

        return reports;
    }
}
