namespace HWGA.Theme05.Concurrent.HardRequestMultiplexing;

public record Request(
    Guid Id,
    string Action = "getProfileById" /*, additional fields*/
);
