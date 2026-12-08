namespace InlammningUseCase.Domain.Common;

/// <summary>
/// En affärsregel nekade handlingen. Mappas till 400 av API-lagret.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}

/// <summary>
/// Handlingen krockar med ett tillstånd som redan finns, t.ex. ett andra
/// utfall på samma råd (MB-5). Mappas till 409.
/// </summary>
public sealed class DomainConflictException : DomainException
{
    public DomainConflictException(string message) : base(message) { }
}

/// <summary>
/// Handlingen är inte tillåten för den som försöker – tilldelning över
/// verkstadsgräns (MB-3), utfall på någon annans uppdrag (MB-5). Mappas till
/// 403. Regeln ligger i domänen och inte bara i endpointen, så att en ny
/// endpoint som glömmer rollkontrollen ändå nekas.
/// </summary>
public sealed class DomainForbiddenException : DomainException
{
    public DomainForbiddenException(string message) : base(message) { }
}
