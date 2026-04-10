namespace Lab1PD.Factory_Method;

public class AzureProvider : CloudProvider
{
    protected override IVirtualMachine CreateVirtualMachine() => new WindowsServerVm();
}
