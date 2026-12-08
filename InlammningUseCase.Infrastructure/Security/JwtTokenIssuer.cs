using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using InlammningUseCase.Application.UseCases;
using InlammningUseCase.Domain.Users;
using Microsoft.IdentityModel.Tokens;

namespace InlammningUseCase.Infrastructure.Security;

/// <summary>Namnen på de claims som bär behörigheten. Delas med API-lagret.</summary>
public static class ServiceraadClaims
{
    public const string DealerId = "dealer_id";
    public const string TechnicianId = "technician_id";
    public const string Region = "region";
}

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "serviceraad";
    public string Audience { get; set; } = "serviceraad";
    public int MinutesValid { get; set; } = 480;
}

/// <summary>
/// Utfärdar en JWT med rollen som <see cref="ClaimTypes.Role"/>, så att
/// <c>[Authorize(Roles = "...")]</c> fungerar rakt av, plus DealerId och
/// TechnicianId som claims (07, Teknikval).
/// </summary>
public sealed class JwtTokenIssuer(JwtOptions options) : ITokenIssuer
{
    public (string Token, DateTimeOffset ExpiresAt) Issue(AppUser user)
    {
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(options.MinutesValid);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.DisplayName),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        if (user.DealerId.HasValue)
            claims.Add(new Claim(ServiceraadClaims.DealerId, user.DealerId.Value.ToString()));

        if (user.TechnicianId.HasValue)
            claims.Add(new Claim(ServiceraadClaims.TechnicianId, user.TechnicianId.Value.ToString()));

        if (user.Region is not null)
            claims.Add(new Claim(ServiceraadClaims.Region, user.Region));

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}

internal static class JwtRegisteredClaimNames
{
    public const string Sub = "sub";
}
