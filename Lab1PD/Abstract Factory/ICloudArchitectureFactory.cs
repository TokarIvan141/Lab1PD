namespace Lab1PD.Abstract_Factory;

public interface ICloudArchitectureFactory
{
    IComputeResource CreateCompute();
    INetworkResource CreateNetwork();
}
