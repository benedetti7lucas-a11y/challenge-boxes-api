using TecnomBoxesApi.Domain.Entities;

namespace TecnomBoxesApi.Application.Interfaces;

public interface IAppointmentService
{
    Task<IEnumerable<Appointment>> GetAllAppointmentsAsync();
    Task<Appointment> CreateAppointmentAsync(Appointment appointment);
    Task<bool> ValidateWorkshopExistsAsync(int placeId);
    Task<string> GetWorkshopNameAsync(int placeId);
}