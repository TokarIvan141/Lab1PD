namespace Lab1PD.Abstract_Factory;

public class AzureVNet : INetworkResource
{
    public void ConfigureRouting() => Console.WriteLine("Configuring Azure VNet Routing...");
}
