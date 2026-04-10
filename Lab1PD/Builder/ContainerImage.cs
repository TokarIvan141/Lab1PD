namespace Lab1PD.Builder;

public class ContainerImage
{
    public string BaseOs { get; set; } = string.Empty;
    public string EntryPoint { get; set; } = string.Empty;
    public List<string> ExposedPorts { get; } = new();
    public Dictionary<string, string> EnvironmentVariables { get; } = new();

    public override string ToString() =>
        $"Container [OS: {BaseOs}, Entry: {EntryPoint}, Ports: {string.Join(",", ExposedPorts)}]";
}
