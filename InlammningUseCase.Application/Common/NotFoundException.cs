namespace InlammningUseCase.Application.Common;

/// <summary>
/// Resursen finns inte. Mappas till 404. Skiljt från ett nekande, som är 403
/// även när raden finns – se 06, "403 eller 404?".
/// </summary>
public sealed class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}
