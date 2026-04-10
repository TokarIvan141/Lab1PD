namespace Lab1PD.Factory_Method;

public class AwsProvider : CloudProvider
{
    protected override IVirtualMachine CreateVirtualMachine() => new UbuntuVm();
}
