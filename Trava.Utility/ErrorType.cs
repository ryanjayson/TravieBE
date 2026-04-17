public enum ErrorType
{
    // --- 0-99: Success & Default ---
    /// <summary>
    /// Indicates that the operation was completely successful. (Usually not returned as an error).
    /// </summary>
    None = 0,

    // --- 100-199: Validation and Input Errors (Maps to HTTP 400 Bad Request) ---
    /// <summary>
    /// The input model or parameters failed basic validation rules (e.g., fields are missing or invalid format).
    /// </summary>
    Validation = 100,

    /// <summary>
    /// A required field or related resource ID was missing in the request.
    /// </summary>
    RequiredFieldMissing = 101,

    /// <summary>
    /// The specified value is not within an acceptable range.
    /// </summary>
    ValueOutOfRange = 102,

    // --- 200-299: Resource State Errors (Maps to HTTP 404 Not Found / 409 Conflict) ---
    /// <summary>
    /// The specified resource (e.g., ID) could not be located in the system.
    /// </summary>
    NotFound = 200,

    /// <summary>
    /// The resource already exists and cannot be created again (e.g., duplicate unique key).
    /// </summary>
    Conflict = 201,

    /// <summary>
    /// The resource exists but is currently disabled or inactive, preventing the requested action.
    /// </summary>
    ResourceInactive = 202,

    /// <summary>
    /// An operation failed due to a violation of a business rule or dependency (e.g., cannot delete an invoice that has payments).
    /// </summary>
    DependencyConstraint = 203,

    // --- 300-399: Authentication/Authorization Errors (Maps to HTTP 401 Unauthorized / 403 Forbidden) ---
    /// <summary>
    /// The request is missing valid authentication credentials (e.g., missing token).
    /// </summary>
    Unauthorized = 300,

    /// <summary>
    /// The user is authenticated but does not have permission to perform the action.
    /// </summary>
    Forbidden = 301,

    // --- 400-499: Infrastructure/External Errors (Maps to HTTP 500 Internal Server Error / 503 Service Unavailable) ---
    /// <summary>
    /// An expected external API or service call failed (e.g., payment gateway timeout).
    /// </summary>
    ExternalServiceFailure = 400,

    /// <summary>
    /// A concurrency issue was detected during a database update.
    /// </summary>
    Concurrency = 401,

    /// <summary>
    /// A general, unhandled exception or critical error occurred in the service layer.
    /// </summary>
    InternalServerError = 499
}