namespace Lab1PD.Prototype;

public class DatabaseNodeTemplate : IPrototype<DatabaseNodeTemplate>
{
    public string NodeName { get; set; }
    public string IpAddress { get; set; }
    public int MaxConnections { get; set; }
    public Dictionary<string, string> EngineSettings { get; set; }

    public DatabaseNodeTemplate(string nodeName, string ipAddress)
    {
        NodeName = nodeName;
        IpAddress = ipAddress;
        EngineSettings = new Dictionary<string, string>();
    }

    public DatabaseNodeTemplate Clone()
    {
        var clone = (DatabaseNodeTemplate)this.MemberwiseClone();

        clone.EngineSettings = new Dictionary<string, string>(this.EngineSettings);

        return clone;
    }

    public override string ToString() =>
        $"Node: {NodeName} ({IpAddress}), Connections: {MaxConnections}, Settings Count: {EngineSettings.Count}";
}
