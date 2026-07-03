namespace Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(string username, string role);

        string GenerateRefreshToken();
        string GenerateToken(string v);
    }
}