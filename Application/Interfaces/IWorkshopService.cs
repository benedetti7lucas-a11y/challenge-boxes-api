using TecnomBoxesApi.Domain.Entities;

namespace TecnomBoxesApi.Application.Interfaces;

public interface IWorkshopService
{
    Task<IEnumerable<Workshop>> GetActiveWorkshopsAsync();
    Task<Workshop?> GetWorkshopByIdAsync(int id);
    Task<bool> WorkshopExistsAsync(int id);
}

public interface IMemoryRepository
{
    void AddAppointment(Appointment appointment);
    IEnumerable<Appointment> GetAllAppointments();
    bool HasConflictingAppointment(int placeId, DateTime appointmentAt);
}