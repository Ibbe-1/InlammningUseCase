using System.Security.Claims;
using InlammningUseCase.Application.Abstractions;
using InlammningUseCase.Domain.Users;
using InlammningUseCase.Infrastructure.Security;

namespace InlammningUseCase.Api.Auth;

/// <summary>
/// Läser den inloggade användaren ur tokens claims. Roll, DealerId,
/// TechnicianId och Region kommer härifrån – aldrig ur anropets kropp eller
/// query (07, Säkerhet). Det är skillnaden mellan en behörighetsmodell och ett
/// värde som går att byta.
/// </summary>
public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public Guid Id => Guid.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
        ? id
        : Guid.Empty;

    public UserRole Role => Enum.TryParse<UserRole>(Principal?.FindFirstValue(ClaimTypes.Role), out var role)
        ? role
        : throw new InvalidOperationException("Token saknar roll");

    public Guid? DealerId => Guid.TryParse(Principal?.FindFirstValue(ServiceraadClaims.DealerId), out var id)
        ? id
        : null;

    public Guid? TechnicianId => Guid.TryParse(Principal?.FindFirstValue(ServiceraadClaims.TechnicianId), out var id)
        ? id
        : null;

    public string? Region => Principal?.FindFirstValue(ServiceraadClaims.Region);
}
