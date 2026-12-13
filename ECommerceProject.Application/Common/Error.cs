using System.Text.Json.Serialization;

namespace ECommerceProject.Application.Common
{
    public sealed record Error(string Code, string Description, ErrorType ErrorType = ErrorType.Failure)
    {
        public static Error Failure(string code = "General.Failure", string description = "A general failure has occurred.")
             => new(code, description);

        public static Error Validation(string code = "General.Validation", string description = "A validation error has occurred.")
            => new(code, description, ErrorType.Validation);

        public static Error NotFound(string code = "General.NotFound", string description = "The requested resource was not found.")
            => new(code, description, ErrorType.NotFound);

        public static Error Conflict(string code = "General.Conflict", string description = "A conflict has occurred.")
            => new(code, description, ErrorType.Conflict);

        public static Error UnAuthorized(string code = "General.UnAuthorized", string description = "Access is denied due to missing or invalid authorization.")
            => new(code, description, ErrorType.UnAuthorized);

        public static Error Forbidden(string code = "General.Forbidden", string description = "This operation is forbidden.")
            => new(code, description, ErrorType.Forbidden);

        public static Error InvalidCredentials(string code = "General.InvalidCredentials", string description = "The provided credentials are invalid.")
            => new(code, description, ErrorType.InvalidCredentials);
    }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ErrorType
    { 
        Failure = 0,
        Validation = 1,
        NotFound = 2,
        Conflict = 3,
        UnAuthorized = 4,
        Forbidden = 5,
        InvalidCredentials = 6
    }
}