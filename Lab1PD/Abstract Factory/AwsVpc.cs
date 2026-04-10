namespace Lab1PD.Abstract_Factory;

public class AwsVpc : INetworkResource
{
    public void ConfigureRouting() => Console.WriteLine("Configuring AWS VPC Routing...");
}
