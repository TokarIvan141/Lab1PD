namespace Lab1PD.Factory;

public class BlockStorage : IStorageService
{
    public void Mount() => Console.WriteLine("Mounting AWS EBS Block Storage...");
}
