using FluentValidation;
using TecnomBoxesApi.Application.DTOs;
using TecnomBoxesApi.Application.Interfaces;

namespace TecnomBoxesApi.Application.Validators;

public class CreateAppointmentRequestValidator : AbstractValidator<CreateAppointmentRequestDto>
{
    private readonly IMemoryRepository _repository;

    public CreateAppointmentRequestValidator(IMemoryRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.Contact)
            .NotNull().WithMessage("El contacto es requerido")
            .SetValidator(new CreateContactDtoValidator());

        RuleFor(x => x.AppointmentAt)
            .NotEmpty().WithMessage("La fecha de la cita es requerida")
            .Must(BeAFutureDate).WithMessage("La fecha de la cita debe ser en el futuro");

        RuleFor(x => x.ServiceType)
            .NotEmpty().WithMessage("El tipo de servicio es requerido")
            .MaximumLength(50).WithMessage("El tipo de servicio no puede exceder 50 caracteres");

        RuleFor(x => x.PlaceId)
            .GreaterThan(0).WithMessage("El ID del lugar debe ser mayor a 0");

        RuleFor(x => x.Vehicle)
            .SetValidator(new CreateVehicleDtoValidator()!)
            .When(x => x.Vehicle != null);

        RuleFor(x => x)
            .Must(appointment => !_repository.HasConflictingAppointment(appointment.PlaceId, appointment.AppointmentAt))
            .WithMessage(appointment => $"Ya existe un turno agendado en la fecha/hora seleccionada en este taller")
            .WithName("AppointmentAt");
    }

    private static bool BeAFutureDate(DateTime date)
    {
        return date > DateTime.UtcNow;
    }
}

public class CreateContactDtoValidator : AbstractValidator<CreateContactDto>
{
    public CreateContactDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del contacto es requerido")
            .MaximumLength(100).WithMessage("El nombre del contacto no puede exceder 100 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email del contacto es requerido")
            .EmailAddress().WithMessage("El formato del email del contacto es inválido");

        RuleFor(x => x.Phone)
            .MaximumLength(20).WithMessage("El teléfono del contacto no puede exceder 20 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Phone));
    }
}

public class CreateVehicleDtoValidator : AbstractValidator<CreateVehicleDto>
{
    public CreateVehicleDtoValidator()
    {
        RuleFor(x => x.Make)
            .MaximumLength(50).WithMessage("La marca del vehículo no puede exceder 50 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Make));

        RuleFor(x => x.Model)
            .MaximumLength(50).WithMessage("El modelo del vehículo no puede exceder 50 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Model));

        RuleFor(x => x.Year)
            .GreaterThan(1900).WithMessage("El año del vehículo debe ser mayor a 1900")
            .LessThanOrEqualTo(DateTime.Now.Year + 1).WithMessage("El año del vehículo no puede ser en el futuro")
            .When(x => x.Year.HasValue);

        RuleFor(x => x.LicensePlate)
            .MaximumLength(20).WithMessage("La placa del vehículo no puede exceder 20 caracteres")
            .When(x => !string.IsNullOrEmpty(x.LicensePlate));
    }
}