using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using TecnomBoxesApi.Application.DTOs;
using TecnomBoxesApi.Application.Interfaces;
using TecnomBoxesApi.Domain.Entities;

namespace TecnomBoxesApi.Infrastructure.Services;

public class TecnomApiClient : ITecnomApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private const string CacheKey = "workshops_cache";
    private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(10);

    public TecnomApiClient(HttpClient httpClient, IMemoryCache cache)
    {
        _httpClient = httpClient;
        _cache = cache;

        var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes("max@tecnom.com.ar:b0x3sApp"));
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
    }

    public async Task<IEnumerable<Workshop>> GetWorkshopsAsync()
    {
        if (_cache.TryGetValue(CacheKey, out IEnumerable<Workshop>? cachedWorkshops))
        {
            return cachedWorkshops!;
        }

        try
        {
            var response = await _httpClient.GetAsync("/api/v1/places/workshops");
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var apiData = JsonConvert.DeserializeObject<WorkshopApiData[]>(jsonContent);

            if (apiData == null)
            {
                return [];
            }

            var workshops = apiData.Select(w => new Workshop
            {
                Id = w.Id,
                Name = w.Name,
                Address = w.Address,
                Phone = w.Phone ?? string.Empty,
                Email = w.Email ?? string.Empty,
                IsActive = w.IsActive
            }).ToList();

            _cache.Set(CacheKey, workshops, CacheExpiration);

            return workshops;
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException("Unable to fetch workshops from external API", ex);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException("Invalid response format from external API", ex);
        }
    }
}