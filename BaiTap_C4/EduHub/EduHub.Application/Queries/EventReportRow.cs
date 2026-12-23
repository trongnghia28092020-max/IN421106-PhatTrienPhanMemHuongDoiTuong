namespace EduHub.Application.Queries;

public record EventReportRow(
    string EventName,
    string ClubName,
    int Capacity,
    int Registered,
    double FillRate);