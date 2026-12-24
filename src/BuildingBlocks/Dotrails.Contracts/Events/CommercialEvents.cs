namespace Dotrails.Contracts.Events;

public sealed record BookingConfirmed(
    Guid BookingId,
    string BookingReference,
    Guid CustomerId,
    string CustomerEmail,
    IReadOnlyList<Guid> TrainRunIds,
    decimal TotalAmount,
    string Currency,
    DateTimeOffset ConfirmedAtUtc);

public sealed record BookingCancelled(
    Guid BookingId,
    string BookingReference,
    Guid CustomerId,
    IReadOnlyList<Guid> TrainRunIds,
    DateTimeOffset CancelledAtUtc);
