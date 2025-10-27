namespace Core.ISecurity
{
    public interface ITokenService
    {
        string GenerateToken(int userId, string email, bool isAdmin);
    }
}
