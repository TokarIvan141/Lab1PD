namespace Lab1PD.Abstract_Factory;

public class AzureArchitectureFactory : ICloudArchitectureFactory
{
    public IComputeResource CreateCompute() => new AzureVirtualMachine();
    public INetworkResource CreateNetwork() => new AzureVNet();
}
