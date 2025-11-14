namespace LamaMembers.App.Dtos;

public class DashboardStatsDto
{
    public int TotalMiembros { get; set; }
    public int NuevosUltimoMes { get; set; }
    public int Prospectos { get; set; }
    public int Rockets { get; set; }
    public int FullColors { get; set; }
    public double CrecimientoPorcentual { get; set; }

    public List<CategoryStatDto> Rangos { get; set; } = new();
    public List<CategoryStatDto> Ciudades { get; set; } = new();
    public List<TrendPointDto> TendenciaAltas { get; set; } = new();
    public List<InsightDto> Insights { get; set; } = new();
    public List<ReportSummaryDto> Reportes { get; set; } = new();
}

public class CategoryStatDto
{
    public string Nombre { get; set; } = string.Empty;
    public int Valor { get; set; }
    public double Porcentaje { get; set; }
}

public class TrendPointDto
{
    public string Label { get; set; } = string.Empty;
    public int Valor { get; set; }
}

public class InsightDto
{
    public string Titulo { get; set; } = string.Empty;
    public string Detalle { get; set; } = string.Empty;
}

public class ReportSummaryDto
{
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Categoria { get; set; } = "info";
}
