namespace DataNexus.Shared;

public sealed class PipelineOptions
{
    public int MaxBatchSize { get; set; } = 500;
    public int RetryBackoffMs { get; set; } = 500;
}

public sealed class StorageOptions
{
    public string Postgres { get; set; } =
        "Host=localhost;Database=datanexus;Username=postgres;Password=postgres";
    public string Redis { get; set; } = "localhost:6379";
}
