using MemberApi.Common;

namespace MemberApi.Exceptions;

public class AppValidationException : Exception
{
    public List<ErrorDetail> Errors { get; }

    public AppValidationException(List<ErrorDetail> errors, string message = "Validation failed")
        : base(message)
    {
        Errors = errors;
    }
}
