using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1PD.Abstract_Factory;

public class AzureVirtualMachine : IComputeResource
{
    public void Allocate() => Console.WriteLine("Allocating Azure VM...");
}
