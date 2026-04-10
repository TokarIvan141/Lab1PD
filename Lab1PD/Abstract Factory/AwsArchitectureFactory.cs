namespace Lab1PD.Abstract_Factory;

public class AwsArchitectureFactory : ICloudArchitectureFactory
{
    public IComputeResource CreateCompute() => new AwsEc2Instance();
    public INetworkResource CreateNetwork() => new AwsVpc();
}
