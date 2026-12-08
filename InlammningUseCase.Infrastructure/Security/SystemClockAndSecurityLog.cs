using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Domain.Users;
using Microsoft.Extensions.Logging;

namespace InlammningUseCase.Infrastructure.Security;

public sealed class SystemClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.UtcNow;
}

/// <summary>
/// NFR-8: varje nekad begäran loggas med användare, resurs och tidpunkt
/// (AK-13.4). Separat logger-kategori, så att säkerhetsloggen går att läsa
/// och larma på för sig.
/// </summary>
public sealed class SecurityLog(ILoggerFactory loggerFactory) : ISecurityLog
{
    private readonly ILogger _logger = loggerFactory.CreateLogger("Serviceraad.Security");

    public void Denied(Guid userId, UserRole role, string resource, string reason)
        => _logger.LogWarning("Nekad begäran: användare {UserId} ({Role}) mot {Resource}. Orsak: {Reason}",
            userId, role, resource, reason);
}
