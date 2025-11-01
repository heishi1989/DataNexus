namespace DataNexus.Domain.Entities
{
    public class RefreshToken
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }

        // Lưu HASH của refresh token (Base64/SHA256). Không lưu plain token.
        public string TokenHash { get; set; } = string.Empty;

        public DateTimeOffset ExpiresAt { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        public bool IsRevoked { get; set; } = false;

        // Rotate chain
        public Guid? ReplacedByTokenId { get; set; }
        public Guid? ParentTokenId { get; set; }

        // Optional (ràng buộc thiết bị / bảo mật)
        public string? Device { get; set; }         // user-agent rút gọn
        public string? IpAddress { get; set; }
    }
}
