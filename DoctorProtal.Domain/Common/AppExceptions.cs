namespace DoctorPortal.Domain.Common
{
    /// <summary>Base class for expected, client-facing failures.</summary>
    public class AppException : Exception
    {
        public AppException(string message, int statusCode = 400) : base(message)
        {
            StatusCode = statusCode;
        }

        public int StatusCode { get; }
    }

    public class NotFoundException : AppException
    {
        public NotFoundException(string message = "Record not found.") : base(message, 404)
        {
        }
    }

    public class ValidationAppException : AppException
    {
        public ValidationAppException(string message) : base(message, 400)
        {
        }
    }

    public class ConflictException : AppException
    {
        public ConflictException(string message) : base(message, 409)
        {
        }
    }

    public class ForbiddenAppException : AppException
    {
        public ForbiddenAppException(string message = "You are not allowed to perform this operation.") : base(message, 403)
        {
        }
    }
}
