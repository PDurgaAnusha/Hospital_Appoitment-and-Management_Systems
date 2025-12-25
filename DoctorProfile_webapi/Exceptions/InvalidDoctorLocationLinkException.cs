using System;

namespace HospitalAppointment.Exceptions
{
    public class InvalidDoctorLocationLinkException : ApplicationException
    {
        public InvalidDoctorLocationLinkException(int doctorId, int locationId)
            : base($"Location ID {locationId} does not belong to Doctor ID {doctorId}.") { }
    }
}