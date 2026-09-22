namespace Bank.Core.Sevices;
public record OperationResult(bool Success, string Message, string? Note = null);
