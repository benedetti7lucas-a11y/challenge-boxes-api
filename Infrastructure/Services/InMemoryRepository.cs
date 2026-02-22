using System.Collections.Concurrent;
using TecnomBoxesApi.Application.Interfaces;
using TecnomBoxesApi.Domain.Entities;

namespace TecnomBoxesApi.Infrastructure.Services;

public class InMemoryRepository : IMemoryRepository
{
    private readonly ConcurrentBag<Appointment> _appointments = new();

    public void AddAppointment(Appointment appointment)
    {
        _appointments.Add(appointment);
    }

    public IEnumerable<Appointment> GetAllAppointments()
    {
        return _appointments.ToArray();
    }
}