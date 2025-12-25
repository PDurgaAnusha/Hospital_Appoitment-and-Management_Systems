//using System;

//namespace HospitalAppointment.Exceptions
//{
//    public class DoctorNotFoundException : ApplicationException
//    {
//        public DoctorNotFoundException(int id)
//            : base($"Doctor with ID {id} was not found.") { }

//    }

//}

using System;

namespace HospitalAppointment.Exceptions
{
    public class DoctorNotFoundException : ApplicationException
    {
        public DoctorNotFoundException(int id)
            : base($"Doctor with ID {id} was not found.") { }

        public DoctorNotFoundException(string name)
            : base($"Doctor with name '{name}' was not found.") { } // ✅ Added overload
    }
}
