using DataNexus.Application.Auth;
using DataNexus.Application.Pipeline;
using DataNexus.Domain.Entities;
using DataNexus.Domain.Interfaces;
using DataNexus.Domain.Interfaces.Repositories;
using DataNexus.Shared;
using DataNexus.Shared.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace DataNexus.Application;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshRepo;
    private readonly IPasswordHasher<UserAccount> _hasher;
    private readonly JwtOptions _jwt;
    private readonly RefreshTokenOptions _rt;

    public AuthService(
        IUserRepository users,
        IPasswordHasher<UserAccount> hasher,
        IOptions<JwtOptions> jwtOptions,
        IRefreshTokenRepository refreshRepo,
        IOptions<RefreshTokenOptions> rt)
    {
        _users = users;
        _hasher = hasher;
        _jwt = jwtOptions.Value;
        _refreshRepo = refreshRepo;
        _rt = rt.Value;
    }

    // Đăng nhập + cấp refresh
    public async Task<(bool ok, string? accessToken, string? refreshToken, Guid refreshTokenId, string? error)>
        LoginWithRefreshAsync(string username, string password, string? device = null, string? ip = null, CancellationToken ct = default)
    {
        var (ok, token, error) = await LoginAsync(username, password, ct);
        if (!ok) return (false, null, null, Guid.Empty, error);

        var user = await _users.FindByUsernameAsync(username, ct);
        if (user is null) return (false, null, null, Guid.Empty, "User not found after login");

        var (refresh, refreshHash) = GenerateRefreshTokenHashAndPlain();
        var rtEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = refreshHash,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(_rt.DaysToLive),
            Device = _rt.BindToDevice ? device : null,
            IpAddress = _rt.BindToIp ? ip : null
        };
        await _refreshRepo.AddAsync(rtEntity, ct);

        return (true, token, refresh, rtEntity.Id, null);
    }

    public async Task<(bool ok, string? token, string? error)> LoginAsync(string username, string password, CancellationToken ct = default)
    {
        var user = await _users.FindByUsernameAsync(username, ct);
        if (user is null || !user.IsActive)
            return (false, null, "Invalid username or inactive user");

        var verify = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (verify == PasswordVerificationResult.Failed)
        {
            user.FailedLoginCount++;
            await _users.UpdateAsync(user, ct);
            return (false, null, "Invalid credentials");
        }

        // Optional: nâng cấp hash nếu cần (SuccessRehashNeeded)
        if (verify == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _hasher.HashPassword(user, password);
            await _users.UpdateAsync(user, ct);
        }

        user.FailedLoginCount = 0;
        user.LastLoginAt = DateTimeOffset.Now;
        await _users.UpdateAsync(user, ct);
        var token = GenerateJwtToken(user);
        return (true, token, null);
    }

    private string GenerateJwtToken(UserAccount user)
    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, user.Username),
        };

        var roles = (user.Roles ?? "User").Split(',', StringSplitOptions.RemoveEmptyEntries
            | StringSplitOptions.TrimEntries);

        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.AccessTokenMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Tạo refresh token dạng plain và hash của nó.
    /// </summary>
    /// <returns></returns>
    private (string plainToken, string hasBase64) GenerateRefreshTokenHashAndPlain()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        var plain = Convert.ToBase64String(bytes);

        var hash = HashRefreshToken(plain);
        return (plain, hash);
    }

    private static string HashRefreshToken(string plain)
    {
        using var sha = SHA256.Create();
        var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(plain));
        return Convert.ToBase64String(hash);
    }

    public async Task<(bool ok, Guid? userId, string? error)> RegisterAsync(
    string username,
    string password,
    string? displayName = null,
    string? roles = null,
    CancellationToken ct = default)
    {
        // 1. Basic validation (service-level)
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return (false, null, "Username and password are required");

        if (username.Length < 3 || password.Length < 8)
            return (false, null, "Username too short or password too weak");

        // 2. Check existing user
        var exist = await _users.FindByUsernameAsync(username, ct);
        if (exist != null)
            return (false, null, "Username already exists");

        // 3. Create user entity
        var user = new UserAccount
        {
            Username = username,
            Roles = string.IsNullOrWhiteSpace(roles) ? "User" : roles,
            IsActive = true,
        };

        // 4. Hash password
        user.PasswordHash = _hasher.HashPassword(user, password);

        // 5. Save to database
        try
        {
            await _users.AddAsync(user, ct);
            return (true, user.Id, null);
        }
        catch (DbUpdateException dbEx)
        {
            // Nếu dùng SQL unique index, handle duplicate key
            // (Phân tích dbEx.InnerException.Message để phân biệt nếu cần)
            return (false, null, "Unable to create user (possible duplicate)");
        }
        catch (Exception ex)
        {
            // Log exception _logger.LogError(ex, "Register failed");
            return (false, null, "Internal server error");
        }
    }

    public async Task<(bool ok, string? accessToken, string? refreshToken, Guid RefreshTokenId, string? error)> RefreshAsync (string refreshToken, string? device = null, string? ip = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return(false, null, null, Guid.Empty, "Refresh token is required");

        var refreshHash = HashRefreshToken(refreshToken);

        // (1) Tìm token hợp lệ
        var candidate = await _dbFindActiveByHash(refreshHash, ct);
        if (candidate is null) return (false, null, null, Guid.Empty, "Invalid or expired refresh token");

        // Kiểm tra ràng buộc thiết bị / IP nếu có
        if (_rt.BindToDevice && candidate.Device != device)
                return (false, null, null, Guid.Empty, "Refresh token device mismatch");
        if (_rt.BindToIp && candidate.IpAddress != ip)
                return (false, null, null, Guid.Empty, "Refresh token IP mismatch");
        // (2) Tìm user
        var user = await _users.FindByIdAsync(candidate.UserId, ct);
        if (user is null || !user.IsActive)
            return (false, null, null, Guid.Empty, "User inactive");

        // (3) cấp access token mới
        var newAccess = GenerateJwtToken(user);

        // (4) Rotate refresh token: thu hồi token cũ, cấp token mới
        var (newRefresh, newRefreshHash) = GenerateRefreshTokenHashAndPlain();

        var next = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = newRefreshHash,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(_rt.DaysToLive),
            ParentTokenId = candidate.Id,
            Device = candidate.Device,
            IpAddress = candidate.IpAddress
        };

        await _refreshRepo.AddAsync(next, ct);

        candidate.IsRevoked = true;
        candidate.ReplacedByTokenId = candidate.Id;
        await _refreshRepo.UpdateAsync(candidate, ct);

        return (true, newAccess, newRefresh, next.Id, null);
    }

    /// <summary>
    /// Tìm refresh token hợp lệ theo userId và hash.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="tokenHash"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    private async Task<RefreshToken?> _dbFindActiveByHash(Guid userId, string tokenHash, CancellationToken ct)
    {
        var active = await _refreshRepo.FindActiveByUserAndHashAsync(userId, tokenHash, ct);
        if (active != null) return active;

        // Nếu không tìm thấy, kiểm tra xem có token nào (bị thu hồi hoặc hết hạn) không
        var any = await _refreshRepo.FindAnyByUserAndHashAsync(userId, tokenHash, ct);
        if (any != null)
        {
            // Token đã bị thu hồi hoặc hết hạn, nhưng vẫn tồn tại trong DB => có thể bị tấn công
            var family = await _refreshRepo.GetFamilyAsync(any.Id, ct);
            await _refreshRepo.RevokeFamilyAsync(family, ct);
        }

        return null;
    }

    private async Task<RefreshToken?> _dbFindActiveByHash(string tokenHash, CancellationToken ct)
    {
        // Tìm token còn hạn & chưa revoke
        var active = await _refreshRepo.FindActiveByHashAsync(tokenHash, ct);
        if (active != null) return active;

        // (Tuỳ chọn) phát hiện reuse: có token trùng hash nhưng đã revoke/hết hạn?
        var any = await _refreshRepo.FindAnyByHashAsync(tokenHash, ct);
        if (any != null)
        {
            // Đây là dấu hiệu reuse/hết hạn → tuỳ chiến lược:
            // 1) return null để chặn, hoặc
            // 2) ném exception chuyên biệt, hoặc
            // 3) revoke cả “gia đình” token:
            var family = await _refreshRepo.GetFamilyAsync(any.Id, ct);
            await _refreshRepo.RevokeFamilyAsync(family, ct);
        }

        return null;
    }

    public async Task RevokeAsync(Guid refreshTokenId, CancellationToken ct = default)
    {
        var token = await _refreshRepo.GetByIdAsync(refreshTokenId, ct);
        if (token is null) return;
        token.IsRevoked = true;
        await _refreshRepo.UpdateAsync(token, ct);
    }
}
