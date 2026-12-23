namespace EduHub.Application.Common.Exceptions;

public sealed class ForbiddenException(string message) : Exception(message);
