namespace DataNexus.Edge.WebApi.Models
{
    public class AuthDtos
    {
        public sealed record LoginRequest(string UserName, string Password);

        public sealed record LoginResponsed(
            string AccessToken,
            string RefreshToken,
            DateTimeOffset AccesTokenExpiresAt,
            DateTimeOffset RefreshTokenExpiresAt
        );

        public sealed record RefreshTokenRequest(string RefreshToken);
    }
}
