namespace Lab1PD.Factory;

public class BlobStorage : IStorageService
{
    public void Mount() => Console.WriteLine("Mounting AWS S3 Blob Storage...");
}
