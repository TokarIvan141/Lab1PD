namespace Lab1PD.Factory;

public static class StorageFactory
{
    public static IStorageService CreateStorage(string storageType) => storageType.ToLower() switch
    {
        "blob" => new BlobStorage(),
        "block" => new BlockStorage(),
        _ => throw new ArgumentException(nameof(storageType))
    };
}
