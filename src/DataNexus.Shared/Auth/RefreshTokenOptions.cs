namespace DataNexus.Shared.Auth
{
    public class RefreshTokenOptions
    {
        public int DaysToLive { get; set; } = 14; // thời hạn refresh token
        public bool BindToDevice { get; set; } = true; // ràng buộc thiết bị (user-agent)
        public bool BindToIp { get; set; } = false; // ràng buộc địa chỉ IP
    }
}
