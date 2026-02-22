using TecnomBoxesApi.Application.Interfaces;
using TecnomBoxesApi.Domain.Entities;

namespace TecnomBoxesApi.Infrastructure.Services;

public class WorkshopService : IWorkshopService
{
    private readonly ITecnomApiClient _tecnomApiClient;

    public WorkshopService(ITecnomApiClient tecnomApiClient)
    {
        _tecnomApiClient = tecnomApiClient;
    }

    public async Task<IEnumerable<Workshop>> GetActiveWorkshopsAsync()
    {
        try
        {
            var workshops = await _tecnomApiClient.GetWorkshopsAsync();
            var activeWorkshops = workshops.Where(w => w.IsActive).ToList();

            return activeWorkshops;
        }
        catch
        {
            throw;
        }
    }

    public async Task<Workshop?> GetWorkshopByIdAsync(int id)
    {
        try
        {
            var workshops = await _tecnomApiClient.GetWorkshopsAsync();
            return workshops.FirstOrDefault(w => w.Id == id && w.IsActive);
        }
        catch
        {
            throw;
        }
    }

    public async Task<bool> WorkshopExistsAsync(int id)
    {
        try
        {
            var workshop = await GetWorkshopByIdAsync(id);
            return workshop != null;
        }
        catch (Exception)
        {
            return false;
        }
    }
}