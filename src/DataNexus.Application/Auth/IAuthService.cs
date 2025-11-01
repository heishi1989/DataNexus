using System.Threading;
using System.Threading.Tasks;

namespace DataNexus.Application.Auth
{
    /// <summary>
    /// Định nghĩa các hành vi xác thực người dùng trong hệ thống.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Đăng nhập bằng username và password.
        /// </summary>
        /// <param name="username">Tên người dùng</param>
        /// <param name="password">Mật khẩu</param>
        /// <param name="ct">Token hủy bỏ</param>
        /// <returns>
        /// Trả về tuple (ok, token, error):
        /// <list type="bullet">
        ///   <item><term>ok</term> true nếu đăng nhập thành công</item>
        ///   <item><term>token</term> chuỗi JWT được cấp</item>
        ///   <item><term>error</term> thông báo lỗi (nếu thất bại)</item>
        /// </list>
        /// </returns>
        Task<(bool ok, string? token, string? error)> LoginAsync(
            string username,
            string password,
            CancellationToken ct = default);

        // Thêm method đăng ký
        Task<(bool ok, Guid? userId, string? error)> RegisterAsync(string username, string password, string? displayName = null, string? roles = null, CancellationToken ct = default);

        // Đăng nhập trả cả access + refresh
        Task<(bool ok, string? accessToken, string? refreshToken, Guid refreshTokenId, string? error)>
            LoginWithRefreshAsync(string username, string password, string? device = null, string? ip = null, CancellationToken ct = default);

        // Dùng refresh token để lấy access + refresh mới
        Task<(bool ok, string? accessToken, string? refreshToken, Guid RefreshTokenId, string? error)> RefreshAsync(
            string refreshToken, 
            string? device = null, 
            string? ip = null, 
            CancellationToken ct = default);

        Task RevokeAsync(Guid refreshTokenId, CancellationToken ct = default);
    }
}
