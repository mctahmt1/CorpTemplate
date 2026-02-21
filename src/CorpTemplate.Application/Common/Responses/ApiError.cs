namespace CorpTemplate.Application.Common.Responses;

public sealed record ApiError(string Code, string Message, string? Field = null);
