namespace DataNexus.Shared;

public interface IStorage
{
    Task IngestAsync(string payload, CancellationToken ct);
}
