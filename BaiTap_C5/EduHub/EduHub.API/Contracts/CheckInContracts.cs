namespace EduHub.API.Contracts;

public sealed record CheckInRequest(string QrToken);
public sealed record QrTokenResponse(string QrToken, DateTime ExpiresAtUtc);
