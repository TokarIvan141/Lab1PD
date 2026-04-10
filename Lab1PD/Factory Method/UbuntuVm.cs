namespace Lab1PD.Factory_Method;

public class UbuntuVm : IVirtualMachine
{
    public void Boot() => Console.WriteLine("Booting Ubuntu 24.04 LTS...");
}
