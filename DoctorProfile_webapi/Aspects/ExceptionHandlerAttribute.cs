using HospitalAppointment.Exceptions;
using HospitalAppointment.Exceptions.HospitalAppointment.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using static HospitalAppointment.Exceptions.Exceptions;

namespace HospitalAppointment.Aspects
{
    public class ExceptionHandlerAttribute : ExceptionFilterAttribute  


    {
        public override void OnException(ExceptionContext context)
        {
            var exception = context.Exception;
            var message = exception.Message;

            context.Result = exception switch
            {
                // Doctor-related exceptions
                DoctorAlreadyExistsException => new ConflictObjectResult(new { error = message }),
                DoctorNotFoundException => new NotFoundObjectResult(new { error = message }),
                DoctorCreationException => new BadRequestObjectResult(new { error = message }),
                DoctorUpdateException => new BadRequestObjectResult(new { error = message }),
                DoctorDeletionException => new BadRequestObjectResult(new { error = message }),
                DoctorSearchException => new BadRequestObjectResult(new { error = message }),
                //DoctorAuthorizationException => new ForbidResult(),

                // Location-related exceptions
                InvalidDoctorLocationException => new BadRequestObjectResult(new { error = message }),
                LocationNotFoundException => new NotFoundObjectResult(new { error = message }),

                // Appointment-related exceptions
                AppointmentNotFoundException => new NotFoundObjectResult(new { error = message }),
                SlotUnavailableException => new BadRequestObjectResult(new { error = message }),
                InvalidAppointmentStatusException => new BadRequestObjectResult(new { error = message }),

                // Notification-related exceptions
                NotificationNotFoundException => new NotFoundObjectResult(new { error = message }),
                NotificationAlreadyReadException => new BadRequestObjectResult(new { error = message }),
                NotificationCreationFailedException => new ObjectResult(new { error = message }) { StatusCode = 500 },

                // Availability-related exceptions
                AvailabilityNotFoundException => new NotFoundObjectResult(new { error = message }),
                AvailabilityNullException => new BadRequestObjectResult(new { error = message }),
                InvalidAvailabilityTimeException => new BadRequestObjectResult(new { error = message }),
                AvailabilityConflictException => new ConflictObjectResult(new { error = message }),
                InvalidDoctorLocationLinkException => new BadRequestObjectResult(new { error = message }),
                DoctorDoubleBookedAcrossLocationsException => new ConflictObjectResult(new { error = message }),

                // Combined exceptions
                DoctorAndLocationNotFoundException => new NotFoundObjectResult(new { error = message }),
                DoctorAvailabilityNotFoundException => new NotFoundObjectResult(new { error = message }),
                DoctorLocationAvailabilityNotFoundException => new NotFoundObjectResult(new { error = message }),

                // Date-related exceptions
                DateAvailabilityNotFoundException => new NotFoundObjectResult(new { error = message }),
                DateDoctorAvailabilityNotFoundException => new NotFoundObjectResult(new { error = message }),
                DateDoctorLocationAvailabilityNotFoundException => new NotFoundObjectResult(new { error = message }),

                // Middleware and general exceptions
                System.UnauthorizedAccessException => new UnauthorizedObjectResult(new { error = message }),
                ProfileNotFoundException => new NotFoundObjectResult(new { error = message }),
                ValidationException => new BadRequestObjectResult(new { error = message }),
                MissingDataException => new ObjectResult(new { error = message }) { StatusCode = 206 },
                NavigationException => new ObjectResult(new { error = message }) { StatusCode = 502 },

                // User-related exceptions
                UserNotFoundException => new NotFoundObjectResult(new { error = message }),
                UserIdAlreadyExistsException => new ConflictObjectResult(new { error = message }),

                // Rating-related exceptions
                InvalidRatingException => new BadRequestObjectResult(new { error = message }),

                // General exceptions
                Exceptions.NotFoundException => new NotFoundObjectResult(new { error = message }),
                BadRequestException => new BadRequestObjectResult(new { error = message }),

                // Fallback
                _ => new ObjectResult(new { error = "An unexpected error occurred." }) { StatusCode = 500 }
            };

            context.ExceptionHandled = true;
        }
    }
}