using TecnomBoxesApi.Domain.Entities;

namespace TecnomBoxesApi.Application.Interfaces;

public interface ITecnomApiClient
{
    Task<IEnumerable<Workshop>> GetWorkshopsAsync();
}