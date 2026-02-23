# Tecnom Boxes API - Workshop Appointment System

API REST para gestión de reservas de turnos en talleres mecánicos.

**Proyecto FrontEnd github** https://github.com/benedetti7lucas-a11y/challenge-boxes-frontend

## Tecnologías

- **.NET 8**
- **Carter** (Minimal APIs modulares)
- **FluentValidation**
- **Polly** (resiliencia HTTP)
- **IMemoryCache**

## Requisitos

- **.NET 8 SDK** - [Descargar](https://dotnet.microsoft.com/download/dotnet/8.0)

## Instalación y Ejecución

```bash
# Ejecutar proyecto (restaura dependencias automáticamente)
dotnet run
```

**Aplicación disponible en:**

- HTTP: http://localhost:5000
- Swagger UI: http://localhost:5000

## API Endpoints

- `GET /api/workshops` - Talleres activos
- `GET /api/appointments` - Todos los turnos
- `POST /api/appointments` - Crear turno
- `GET /health` - Health check

## Ejemplo de Creación de Turno

```json
POST /api/appointments
{
  "place_id": 123,
  "appointment_at": "2026-03-01T14:30:00Z",
  "service_type": "Mantenimiento",
  "contact": {
    "name": "Juan Pérez",
    "email": "juan@email.com",
    "phone": "+54 11 1234-5678"
  },
  "vehicle": {
    "make": "Toyota",
    "model": "Corolla",
    "year": 2020,
    "license_plate": "ABC 123"
  }
}
```

```

```
