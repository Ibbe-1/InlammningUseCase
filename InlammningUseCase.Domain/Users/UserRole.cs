namespace InlammningUseCase.Domain.Users;

/// <summary>De fem rollerna i behörighetsmatrisen (06, AK-13.1).</summary>
public enum UserRole
{
    Analytiker = 1,
    Verkstadschef = 2,
    Tekniker = 3,
    Regionkontor = 4,
    Admin = 5
}
