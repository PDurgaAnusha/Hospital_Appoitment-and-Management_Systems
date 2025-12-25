namespace HospitalAppointment.Exceptions
{
    public class Exceptions
    {
        // Thrown when a user ID already exists
        public class UserIdAlreadyExistsException : ApplicationException
        {
            public UserIdAlreadyExistsException() { }
            public UserIdAlreadyExistsException(string message) : base(message) { }
        }

        // Thrown when a user is not found
        public class UserNotFoundException : ApplicationException
        {
            public UserNotFoundException() { }
            public UserNotFoundException(string message) : base(message) { }
        }

        // Thrown when a rating is invalid
        public class InvalidRatingException : ApplicationException
        {
            public InvalidRatingException() { }
            public InvalidRatingException(string message) : base(message) { }
        }

        // Generic not found exception
        public class NotFoundException : Exception
        {
            public NotFoundException() { }
            public NotFoundException(string message) : base(message) { }
        }

        // Generic bad request exception
        public class BadRequestException : Exception
        {
            public BadRequestException() { }
            public BadRequestException(string message) : base(message) { }
        }

        // Thrown when user creation fails
        public class UserCreationException : Exception
        {
            public UserCreationException() { }
            public UserCreationException(string message) : base(message) { }
        }
    }
}