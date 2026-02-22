using TecnomBoxesApi.Application.Interfaces;
using TecnomBoxesApi.Domain.Entities;

namespace TecnomBoxesApi.Infrastructure.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IMemoryRepository _repository;
    private readonly IWorkshopService _workshopService;

    public AppointmentService(
        IMemoryRepository repository,
        IWorkshopService workshopService)
    {
        _repository = repository;
        _workshopService = workshopService;
    }
    public Task<IEnumerable<Appointment>> GetAllAppointmentsAsync()
    {
        var appointments = _repository.GetAllAppointments();
        return Task.FromResult(appointments);
    }

    public async Task<Appointment> CreateAppointmentAsync(Appointment appointment)
    {
        try
        {
            if (!int.TryParse(appointment.PlaceId, out int placeIdInt) ||
                !await ValidateWorkshopExistsAsync(placeIdInt))
            {
                throw new ArgumentException($"Workshop with ID '{appointment.PlaceId}' does not exist or is not active");
            }

            appointment.WorkshopName = await GetWorkshopNameAsync(placeIdInt);

            _repository.AddAppointment(appointment);


            return appointment;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<bool> ValidateWorkshopExistsAsync(int placeId)
    {
        return await _workshopService.WorkshopExistsAsync(placeId);
    }

    public async Task<string> GetWorkshopNameAsync(int placeId)
    {
        var workshop = await _workshopService.GetWorkshopByIdAsync(placeId);
        return workshop?.Name ?? "Unknown Workshop";
    }
}