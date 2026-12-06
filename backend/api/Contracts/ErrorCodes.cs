namespace PeluAR.Api.Contracts;

public static class ErrorCodes
{
    public const string ValidationError = "validation_error";
    public const string InvalidRequest = "invalid_request";
    public const string Unauthorized = "unauthorized";
    public const string Forbidden = "forbidden";
    public const string NotFound = "not_found";
    public const string Conflict = "conflict";
    public const string BusinessRule = "business_rule_violation";
    public const string ConcurrencyConflict = "concurrency_conflict";
    public const string DataConflict = "data_conflict";
    public const string InternalError = "internal_error";
    public const string RateLimitExceeded = "rate_limit_exceeded";
}
