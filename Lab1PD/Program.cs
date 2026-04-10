using Lab1PD;
using Lab1PD.Abstract_Factory;
using Lab1PD.Builder;
using Lab1PD.Factory;
using Lab1PD.Factory_Method;
using Lab1PD.Prototype;
using Lab1PD.Singleton;
using System;

Console.WriteLine("=== 1. Singleton (Одиночка) ===");
var config = CloudConfiguration.Instance;
config.DefaultRegion = "us-east-1";
var anotherConfigRef = CloudConfiguration.Instance;
Console.WriteLine($"Region in config 1: {config.DefaultRegion}");
Console.WriteLine($"Region in config 2: {anotherConfigRef.DefaultRegion}");
Console.WriteLine($"Are references equal? {ReferenceEquals(config, anotherConfigRef)}\n");

Console.WriteLine("=== 2. Simple Factory (Простая Фабрика) ===");
var storage = StorageFactory.CreateStorage("blob");
storage.Mount();
Console.WriteLine();

Console.WriteLine("=== 3. Factory Method (Фабричный Метод) ===");
CloudProvider provider = new AwsProvider();
provider.ProvisionServer();
Console.WriteLine();

Console.WriteLine("=== 4. Abstract Factory (Абстрактная Фабрика) ===");
ICloudArchitectureFactory archFactory = new AzureArchitectureFactory();
var compute = archFactory.CreateCompute();
var network = archFactory.CreateNetwork();
compute.Allocate();
network.ConfigureRouting();
Console.WriteLine();

Console.WriteLine("=== 5. Builder (Строитель) ===");
var container = new ContainerImageBuilder()
    .SetBaseOs("Alpine Linux")
    .SetEntryPoint("/bin/sh")
    .ExposePort("8080")
    .ExposePort("443")
    .AddEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Production")
    .Build();
Console.WriteLine(container);
Console.WriteLine();

Console.WriteLine("=== 6. Prototype (Прототип) ===");
var masterNode = new DatabaseNodeTemplate("DB-Master", "10.0.0.5") { MaxConnections = 1000 };
masterNode.EngineSettings.Add("innodb_buffer_pool_size", "16G");

var replicaNode = masterNode.Clone();
replicaNode.NodeName = "DB-Replica-01";
replicaNode.IpAddress = "10.0.0.6";

Console.WriteLine($"Original: {masterNode}");
Console.WriteLine($"Clone: {replicaNode}");