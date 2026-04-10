using System;

namespace Lab1PD.Singleton;

public sealed class CloudConfiguration
{
    private static readonly Lazy<CloudConfiguration> _instance = new(() => new CloudConfiguration());

    public static CloudConfiguration Instance => _instance.Value;

    public string DefaultRegion { get; set; } = "eu-central-1";
    public string Environment { get; set; } = "Production";

    private CloudConfiguration()
    {}
}