namespace HWGA.Theme06.RequestMultiplexing;

public record Request(
    Guid Id,
    string Action = "getProfileById" /*, additional fields*/
);
