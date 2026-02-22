namespace TecnomBoxesApi.Domain.Entities;

public class Workshop
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
}