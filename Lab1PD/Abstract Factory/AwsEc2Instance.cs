namespace Lab1PD.Abstract_Factory;

public class AwsEc2Instance : IComputeResource
{
    public void Allocate() => Console.WriteLine("Allocating AWS EC2 Instance...");
}
