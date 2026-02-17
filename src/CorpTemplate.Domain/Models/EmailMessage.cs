namespace CorpTemplate.Domain.Models;

public sealed record EmailMessage(
    string ToEmail,
    string Subject,
    string HtmlBody,
    bool IsHtml = true);
