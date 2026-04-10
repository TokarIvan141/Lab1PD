namespace Lab1PD.Factory_Method;

public class WindowsServerVm : IVirtualMachine
{
    public void Boot() => Console.WriteLine("Booting Windows Server 2022...");
}
