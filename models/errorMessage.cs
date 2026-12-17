namespace budget_tracker.models;

public sealed record OperationResult(
    bool Success,
    string? Message = null,
    int StatusCode = 200);
