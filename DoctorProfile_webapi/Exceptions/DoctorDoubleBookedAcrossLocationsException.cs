using System;
namespace HospitalAppointment.Exceptions
{
    namespace HospitalAppointment.Exceptions
    {
        public class DoctorDoubleBookedAcrossLocationsException : ApplicationException
        {
            public DoctorDoubleBookedAcrossLocationsException(DateTime date, TimeSpan startTime, TimeSpan endTime)
                : base($"Doctor has overlapping availability across locations on {date:yyyy-MM-dd} from {startTime} to {endTime}.") { }
        }
    }
}
