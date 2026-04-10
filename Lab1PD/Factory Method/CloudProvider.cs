namespace Lab1PD.Factory_Method;

public abstract class CloudProvider
{
    protected abstract IVirtualMachine CreateVirtualMachine();

    public void ProvisionServer()
    {
        Console.WriteLine("Allocating IP and resources...");
        var vm = CreateVirtualMachine();
        vm.Boot();
    }
}
