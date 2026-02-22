using FluentValidation;
using FluentValidation.Validators;
using TecnomBoxesApi.Application.Interfaces;

namespace TecnomBoxesApi.Application.Validators;

public class PlaceIdExistsValidator<T> : IAsyncPropertyValidator<T, int>
{
    private readonly IWorkshopService _workshopService;

    public PlaceIdExistsValidator(IWorkshopService workshopService)
    {
        _workshopService = workshopService;
    }

    public string Name => "PlaceIdExistsValidator";

    public string GetDefaultMessageTemplate(string errorCode)
    {
        return "The specified workshop '{PropertyValue}' does not exist or is not active";
    }

    public async Task<bool> IsValidAsync(ValidationContext<T> context, int value, CancellationToken cancellation)
    {
        if (value <= 0)
            return false;

        return await _workshopService.WorkshopExistsAsync(value);
    }
}

public static class PlaceIdValidatorExtensions
{
    public static IRuleBuilderOptions<T, int> MustExistAsActiveWorkshop<T>(
        this IRuleBuilder<T, int> ruleBuilder,
        IWorkshopService workshopService)
    {
        return ruleBuilder.SetAsyncValidator(new PlaceIdExistsValidator<T>(workshopService));
    }
}