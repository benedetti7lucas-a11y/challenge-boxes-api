using Newtonsoft.Json;

namespace TecnomBoxesApi.Application.DTOs;

public class WorkshopApiData
{
    [JsonProperty("id")]
    public required int Id { get; set; }

    [JsonProperty("name")]
    public required string Name { get; set; }

    [JsonProperty("formatted_address")]
    public required string Address { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("active")]
    public bool IsActive { get; set; }
}