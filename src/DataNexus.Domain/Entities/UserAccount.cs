namespace DataNexus.Domain.Entities
{
    public class UserAccount
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Username { get; set; } = string.Empty;

        // Hash chuẩn PBKDF2 do PasswordHasher tạo (chứa salt bên trong)
        public string PasswordHash { get; set; } = string.Empty;

        // CSV roles: "Admin,Operator"
        public string Roles { get; set; } = "User";

        public bool IsActive { get; set; } = true;
        public int FailedLoginCount { get; set; } = 0;
        public DateTimeOffset? LastLoginAt { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
