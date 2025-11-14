using System.Net.Http.Json;
using LamaMembers.App.Dtos;

namespace LamaMembers.App.Services;

public class MiembroApiClient
{
    private readonly HttpClient _http;

    public MiembroApiClient(HttpClient http)
    {
        _http = http;
        _http.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "devtoken");
    }

    public async Task<PagedResult<MiembroDto>> GetMiembrosAsync(
        string? search,
        string? ciudad,
        string? rango,
        int page,
        int pageSize,
        string? sort)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(search))
            query.Add($"search={Uri.EscapeDataString(search)}");
        if (!string.IsNullOrWhiteSpace(ciudad))
            query.Add($"ciudad={Uri.EscapeDataString(ciudad)}");
        if (!string.IsNullOrWhiteSpace(rango))
            query.Add($"rango={Uri.EscapeDataString(rango)}");
        query.Add($"page={page}");
        query.Add($"pageSize={pageSize}");
        if (!string.IsNullOrWhiteSpace(sort))
            query.Add($"sort={Uri.EscapeDataString(sort)}");

        var qs = string.Join("&", query);
        var url = $"api/miembros?{qs}";

        var result = await _http.GetFromJsonAsync<PagedResult<MiembroDto>>(url);
        return result ?? new PagedResult<MiembroDto>();
    }

    public async Task<MiembroDto?> GetByIdAsync(int id)
        => await _http.GetFromJsonAsync<MiembroDto>($"api/miembros/{id}");

    public async Task<int> CreateAsync(MiembroDto dto)
    {
        var resp = await _http.PostAsJsonAsync("api/miembros", dto);
        resp.EnsureSuccessStatusCode();
        var created = await resp.Content.ReadFromJsonAsync<MiembroDto>();
        return created?.Id ?? 0;
    }

    public async Task UpdateAsync(int id, MiembroDto dto)
    {
        var resp = await _http.PutAsJsonAsync($"api/miembros/{id}", dto);
        resp.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var resp = await _http.DeleteAsync($"api/miembros/{id}");
        resp.EnsureSuccessStatusCode();
    }

    public string GetExportUrl(string? search, string? ciudad, string? rango, string? sort)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(search))
            query.Add($"search={Uri.EscapeDataString(search)}");
        if (!string.IsNullOrWhiteSpace(ciudad))
            query.Add($"ciudad={Uri.EscapeDataString(ciudad)}");
        if (!string.IsNullOrWhiteSpace(rango))
            query.Add($"rango={Uri.EscapeDataString(rango)}");
        if (!string.IsNullOrWhiteSpace(sort))
            query.Add($"sort={Uri.EscapeDataString(sort)}");

        var qs = string.Join("&", query);
        return $"api/miembros/export?{qs}";
    }

    public async Task ImportCsvAsync(Stream fileStream, string fileName)
    {
        using var content = new MultipartFormDataContent();
        var fileContent = new StreamContent(fileStream);
        content.Add(fileContent, "file", fileName);

        var resp = await _http.PostAsync("api/miembros/import", content);
        resp.EnsureSuccessStatusCode();
    }

    public async Task<DashboardStatsDto> GetDashboardAsync()
    {
        var result = await _http.GetFromJsonAsync<DashboardStatsDto>("api/miembros/dashboard");
        return result ?? new DashboardStatsDto();
    }
}
