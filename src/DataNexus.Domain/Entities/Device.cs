namespace DataNexus.Domain.Entities
{
    public class Device
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string DeviceCode { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;
    }
}
