namespace Dotrails.Contracts.Events;

public sealed record TrainRunStopDto(
    int StopSequence,
    Guid StationId,
    string StationName,
    decimal DistanceFromOriginKm,
    DateTimeOffset? ScheduledArrivalUtc,
    DateTimeOffset? ScheduledDepartureUtc,
    string? PlatformNumber);

public sealed record TrainRunSeatDto(
    string SeatCode,
    short Deck,
    int RowIndex,
    int ColIndex,
    string Zone,
    string Orientation,
    bool HasWindow,
    bool HasPower,
    bool IsTableSeat);

public sealed record TrainRunCoachDto(
    Guid CompositionUnitId,
    string CoachNumber,
    string CarType,
    string? FareClass,
    string? PlatformSector,
    int FromStopSequence,
    int ToStopSequence,
    bool HasWifi,
    bool HasPowerOutlets,
    bool IsQuietCoach,
    bool IsFamilyCoach,
    IReadOnlyList<TrainRunSeatDto> Seats);

public sealed record TrainRunScheduled(
    Guid TrainRunId,
    string TrainNumber,
    Guid RouteId,
    DateOnly ServiceDate,
    IReadOnlyList<TrainRunStopDto> Stops,
    IReadOnlyList<TrainRunCoachDto> Coaches);

public sealed record TrainRunStopTimeDto(
    int StopSequence,
    Guid StationId,
    DateTimeOffset? EstimatedArrivalUtc,
    DateTimeOffset? EstimatedDepartureUtc);

public sealed record TrainRunDelayed(
    Guid TrainRunId,
    string TrainNumber,
    int DelayMinutes,
    string? ReasonCode,
    DateTimeOffset UpdatedAtUtc,
    IReadOnlyList<TrainRunStopTimeDto> UpdatedStops);

public sealed record PlatformChanged(
    Guid TrainRunId,
    string TrainNumber,
    Guid StationId,
    string StationName,
    string? OldPlatform,
    string NewPlatform,
    DateTimeOffset ChangedAtUtc);

public sealed record TrainRunCancelled(
    Guid TrainRunId,
    string TrainNumber,
    string Reason,
    DateTimeOffset CancelledAtUtc);

public sealed record CompositionChanged(
    Guid TrainRunId,
    string TrainNumber,
    IReadOnlyList<TrainRunCoachDto> UpdatedCoaches,
    DateTimeOffset ChangedAtUtc);
