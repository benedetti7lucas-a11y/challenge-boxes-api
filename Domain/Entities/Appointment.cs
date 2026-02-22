namespace TecnomBoxesApi.Domain.Entities;

public class Vehicle
{
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int? Year { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
}

public class Contact
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public string Phone { get; set; } = string.Empty;
}

public class Appointment
{
    public Guid AppointmentId { get; set; } = Guid.NewGuid();
    public required string PlaceId { get; set; }
    public required DateTime AppointmentAt { get; set; }
    public required string ServiceType { get; set; }
    public required Contact Contact { get; set; }
    public Vehicle? Vehicle { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string WorkshopName { get; set; } = string.Empty;
}