using Carter;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using TecnomBoxesApi.Application.DTOs;
using TecnomBoxesApi.Application.Interfaces;
using TecnomBoxesApi.Domain.Entities;

namespace TecnomBoxesApi.Api.Modules;

public class AppointmentModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/appointments")
            .WithTags("Appointments");

        group.MapGet("", GetAllAppointments)
            .WithName("GetAllAppointments")
            .WithSummary("Get all appointments")
            .Produces<IEnumerable<AppointmentResponseDto>>(StatusCodes.Status200OK);

        group.MapPost("", CreateAppointment)
            .WithName("CreateAppointment")
            .WithSummary("Create a new appointment")
            .Produces<AppointmentResponseDto>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError);
    }

    private static async Task<Ok<IEnumerable<AppointmentResponseDto>>> GetAllAppointments(
        IAppointmentService appointmentService)
    {
        var appointments = await appointmentService.GetAllAppointmentsAsync();
        var appointmentsDto = appointments.Select(MapToAppointmentResponse);

        return TypedResults.Ok(appointmentsDto);
    }

    private static async Task<Results<Created<AppointmentResponseDto>, ValidationProblem, ProblemHttpResult>> CreateAppointment(
        CreateAppointmentRequestDto request,
        IAppointmentService appointmentService,
        IValidator<CreateAppointmentRequestDto> validator)
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.ErrorMessage).ToArray()
                    );
                return TypedResults.ValidationProblem(errors);
            }

            var appointment = MapToAppointmentEntity(request);

            var createdAppointment = await appointmentService.CreateAppointmentAsync(appointment);

            var response = MapToAppointmentResponse(createdAppointment);

            return TypedResults.Created($"/api/appointments/{createdAppointment.AppointmentId}", response);
        }
        catch (ArgumentException ex)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["PlaceId"] = [ex.Message]
            });
        }
        catch (Exception)
        {
            return TypedResults.Problem(
                title: "Internal Server Error",
                detail: "An error occurred while creating the appointment",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    private static Appointment MapToAppointmentEntity(CreateAppointmentRequestDto dto)
    {
        var appointment = new Appointment
        {
            PlaceId = dto.PlaceId.ToString(),
            AppointmentAt = dto.AppointmentAt,
            ServiceType = dto.ServiceType,
            Contact = new Contact
            {
                Name = dto.Contact.Name,
                Email = dto.Contact.Email,
                Phone = dto.Contact.Phone
            }
        };

        if (dto.Vehicle != null && (!string.IsNullOrEmpty(dto.Vehicle.Make) ||
            !string.IsNullOrEmpty(dto.Vehicle.Model) || dto.Vehicle.Year.HasValue ||
            !string.IsNullOrEmpty(dto.Vehicle.LicensePlate)))
        {
            appointment.Vehicle = new Vehicle
            {
                Make = dto.Vehicle.Make,
                Model = dto.Vehicle.Model,
                Year = dto.Vehicle.Year,
                LicensePlate = dto.Vehicle.LicensePlate
            };
        }

        return appointment;
    }

    private static AppointmentResponseDto MapToAppointmentResponse(Appointment appointment)
    {
        return new AppointmentResponseDto
        {
            AppointmentId = appointment.AppointmentId.ToString(),
            PlaceId = appointment.PlaceId,
            WorkshopName = appointment.WorkshopName,
            AppointmentAt = appointment.AppointmentAt,
            ServiceType = appointment.ServiceType,
            CreatedAt = appointment.CreatedAt,
            Contact = new ContactDto
            {
                Name = appointment.Contact.Name,
                Email = appointment.Contact.Email,
                Phone = appointment.Contact.Phone
            },
            Vehicle = appointment.Vehicle != null ? new VehicleDto
            {
                Make = appointment.Vehicle.Make,
                Model = appointment.Vehicle.Model,
                Year = appointment.Vehicle.Year,
                LicensePlate = appointment.Vehicle.LicensePlate
            } : null
        };
    }
}