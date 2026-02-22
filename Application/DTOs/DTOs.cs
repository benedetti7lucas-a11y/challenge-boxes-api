using System.Text.Json.Serialization;

namespace TecnomBoxesApi.Application.DTOs;

public class CreateAppointmentRequestDto
{
    [JsonPropertyName("place_id")]
    public required int PlaceId { get; set; }

    [JsonPropertyName("appointment_at")]
    public required DateTime AppointmentAt { get; set; }

    [JsonPropertyName("service_type")]
    public required string ServiceType { get; set; }

    [JsonPropertyName("contact")]
    public required CreateContactDto Contact { get; set; }

    [JsonPropertyName("vehicle")]
    public CreateVehicleDto? Vehicle { get; set; }
}

public class CreateContactDto
{
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("email")]
    public required string Email { get; set; }

    [JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;
}

public class CreateVehicleDto
{
    [JsonPropertyName("make")]
    public string Make { get; set; } = string.Empty;

    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("year")]
    public int? Year { get; set; }

    [JsonPropertyName("license_plate")]
    public string LicensePlate { get; set; } = string.Empty;
}

public class AppointmentResponseDto
{
    public required string AppointmentId { get; set; }
    public required string PlaceId { get; set; }
    public required string WorkshopName { get; set; }
    public required DateTime AppointmentAt { get; set; }
    public required string ServiceType { get; set; }
    public required ContactDto Contact { get; set; }
    public VehicleDto? Vehicle { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ContactDto
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public string Phone { get; set; } = string.Empty;
}

public class VehicleDto
{
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int? Year { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
}

public class WorkshopDto
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}