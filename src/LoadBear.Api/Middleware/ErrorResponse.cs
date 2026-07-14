namespace LoadBear.Api.Middleware;

// Consistent error envelope for every API error response (PRD Section 10).
public class ErrorResponse
{
    public required string ErrorCode { get; init; }
    public required string Message { get; init; }
    public object? Details { get; init; }
    public required string TraceId { get; init; }
}
