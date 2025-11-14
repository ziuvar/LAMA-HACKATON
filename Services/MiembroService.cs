using LamaMembers.App.Dtos;

namespace LamaMembers.App.Services;

// Servicio que usa Blazor (wrap de MiembroApiClient)
public class MiembroService
{
    private readonly MiembroApiClient _client;

    public MiembroService(MiembroApiClient client)
    {
        _client = client;
    }

    public Task<PagedResult<MiembroDto>> GetMiembrosAsync(
        string? search,
        string? ciudad,
        string? rango,
        int page,
        int pageSize,
        string? sort)
        => _client.GetMiembrosAsync(search, ciudad, rango, page, pageSize, sort);

    public Task<MiembroDto?> GetByIdAsync(int id)
        => _client.GetByIdAsync(id);

    public Task<int> CreateAsync(MiembroDto dto)
        => _client.CreateAsync(dto);

    public Task UpdateAsync(int id, MiembroDto dto)
        => _client.UpdateAsync(id, dto);

    public Task DeleteAsync(int id)
        => _client.DeleteAsync(id);

    public string GetExportUrl(string? search, string? ciudad, string? rango, string? sort)
        => _client.GetExportUrl(search, ciudad, rango, sort);

    public Task ImportCsvAsync(Stream fileStream, string fileName)
        => _client.ImportCsvAsync(fileStream, fileName);

    public Task<DashboardStatsDto> GetDashboardAsync()
        => _client.GetDashboardAsync();
}
