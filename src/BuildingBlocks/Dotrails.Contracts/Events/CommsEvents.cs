namespace Dotrails.Contracts.Events;

public sealed record DisruptionPublished(
    Guid IncidentId,
    string Severity,
    string Category,
    Dictionary<string, string> LocalizedTitles,
    Dictionary<string, string> LocalizedMessages,
    IReadOnlyList<Guid> AffectedTrainRunIds,
    IReadOnlyList<Guid> AffectedRouteIds,
    DateTimeOffset PublishedAtUtc);
